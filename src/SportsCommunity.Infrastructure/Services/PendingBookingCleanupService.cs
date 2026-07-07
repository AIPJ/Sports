using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Domain.Enums;
using SportsCommunity.Infrastructure.Persistence;

namespace SportsCommunity.Infrastructure.Services;

/// <summary>
/// Periodically cancels unpaid (Pending) bookings whose hold window has expired
/// and releases the slot they were holding, so abandoned checkouts don't block
/// games or batches indefinitely.
/// </summary>
public class PendingBookingCleanupService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PendingBookingCleanupService> _logger;

    public PendingBookingCleanupService(
        IServiceScopeFactory scopeFactory,
        ILogger<PendingBookingCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        do
        {
            try
            {
                await ReleaseExpiredHoldsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Pending booking cleanup failed.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ReleaseExpiredHoldsAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var cutoff = DateTime.UtcNow - EventBatchCapacity.PendingHold;

        var expired = await db.BookingsSet
            .Where(b => b.Status == BookingStatus.Pending && b.CreatedAt <= cutoff)
            .ToListAsync(cancellationToken);

        if (expired.Count == 0)
            return;

        foreach (var booking in expired)
        {
            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);

        // Release the freed capacity now that the bookings are cancelled.
        foreach (var gameId in expired.Where(b => b.GameId.HasValue).Select(b => b.GameId!.Value).Distinct())
        {
            var released = expired.Count(b => b.GameId == gameId);
            for (var i = 0; i < released; i++)
            {
                await db.GamesSet
                    .Where(g => g.Id == gameId && g.AvailableSlots < g.TotalSlots)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(g => g.AvailableSlots, g => g.AvailableSlots + 1)
                        .SetProperty(g => g.Status, GameStatus.Open), cancellationToken);
            }
        }

        foreach (var batchId in expired.Where(b => b.EventBatchId.HasValue).Select(b => b.EventBatchId!.Value).Distinct())
        {
            var batch = await db.EventBatchesSet.FirstOrDefaultAsync(b => b.Id == batchId, cancellationToken);
            if (batch is null)
                continue;

            var activeCount = await EventBatchCapacity.GetActiveCountAsync(db, batchId, DateTime.UtcNow, cancellationToken);
            EventBatchCapacity.RefreshBatchStatus(batch, activeCount);
            await db.SaveChangesAsync(cancellationToken);
        }

        _logger.LogInformation("Released {Count} expired pending booking hold(s).", expired.Count);
    }
}
