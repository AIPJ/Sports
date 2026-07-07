using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Waitlist.Notifications;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Waitlist.EventHandlers;

/// <summary>
/// Promotes the first waitlisted user when a booking is cancelled.
/// </summary>
public class BookingCancelledWaitlistHandler : INotificationHandler<BookingCancelledNotification>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTime;

    public BookingCancelledWaitlistHandler(IApplicationDbContext context, IDateTimeProvider dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async Task Handle(BookingCancelledNotification notification, CancellationToken cancellationToken)
    {
        if (notification.EventBatchId.HasValue)
        {
            await PromoteBatchWaitlistAsync(notification.EventBatchId.Value, cancellationToken);
            return;
        }

        if (notification.GameId.HasValue)
            await PromoteGameWaitlistAsync(notification.GameId.Value, cancellationToken);
    }

    private async Task PromoteGameWaitlistAsync(Guid gameId, CancellationToken cancellationToken)
    {
        await _context.ExecuteInTransactionAsync(async ct =>
        {
            var next = await _context.WaitlistEntries
                .Where(w => w.GameId == gameId && !w.IsPromoted)
                .OrderBy(w => w.QueuePosition)
                .FirstOrDefaultAsync(ct);

            if (next is null)
                return;

            var game = await _context.Games.FirstAsync(g => g.Id == gameId, ct);

            next.IsPromoted = true;
            next.PromotedAt = _dateTime.UtcNow;
            next.Status = WaitlistStatus.Promoted;
            _context.Update(next);

            var booking = new Booking
            {
                GameId = gameId,
                UserId = next.UserId,
                Amount = game.PricePerPlayer,
                Status = BookingStatus.Waitlisted,
                BookingDate = _dateTime.UtcNow,
                CreatedAt = _dateTime.UtcNow,
                CreatedBy = next.UserId
            };

            game.AvailableSlots = Math.Max(0, game.AvailableSlots - 1);
            game.Status = game.AvailableSlots == 0 ? GameStatus.Full : GameStatus.Open;

            _context.Add(booking);
            _context.Update(game);
            await _context.SaveChangesAsync(ct);
        }, cancellationToken);
    }

    private async Task PromoteBatchWaitlistAsync(Guid batchId, CancellationToken cancellationToken)
    {
        await _context.ExecuteInTransactionAsync(async ct =>
        {
            var next = await _context.WaitlistEntries
                .Where(w => w.EventBatchId == batchId && w.Status == WaitlistStatus.Waiting)
                .OrderBy(w => w.QueuePosition)
                .FirstOrDefaultAsync(ct);

            if (next is null)
                return;

            var batch = await _context.EventBatches
                .Include(b => b.EventTimeSlot)
                .FirstAsync(b => b.Id == batchId, ct);

            next.IsPromoted = true;
            next.PromotedAt = _dateTime.UtcNow;
            next.Status = WaitlistStatus.Promoted;
            _context.Update(next);

            var booking = new Booking
            {
                EventBatchId = batchId,
                UserId = next.UserId,
                Amount = batch.PricePerPlayer,
                Status = BookingStatus.Confirmed,
                BookingDate = _dateTime.UtcNow,
                CreatedAt = _dateTime.UtcNow,
                CreatedBy = next.UserId
            };

            var confirmed = await EventBatchCapacity.GetActiveCountAsync(_context, batchId, _dateTime.UtcNow, ct);
            EventBatchCapacity.RefreshBatchStatus(batch, confirmed + 1);

            _context.Add(booking);
            _context.Update(batch);
            await _context.SaveChangesAsync(ct);
        }, cancellationToken);
    }
}
