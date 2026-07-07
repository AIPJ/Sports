using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Waitlist.Notifications;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Bookings.Commands.CancelBooking;

public class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IMediator _mediator;

    public CancelBookingCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime,
        IMediator mediator)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
        _mediator = mediator;
    }

    public async Task<Unit> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Booking), request.BookingId);

        if (booking.UserId != userId && _currentUser.Role != "SuperAdmin")
        {
            if (booking.GameId.HasValue)
            {
                var game = await _context.Games.FirstAsync(g => g.Id == booking.GameId, cancellationToken);
                var isGameAdmin = await _context.CommunityMembers.AnyAsync(
                    m => m.CommunityId == game.CommunityId && m.UserId == userId &&
                         (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator),
                    cancellationToken);
                if (!isGameAdmin)
                    throw new ForbiddenException();
            }
            else if (booking.EventBatchId.HasValue)
            {
                var communityId = await EventAuthorization.GetCommunityIdForBatchAsync(
                    _context, booking.EventBatchId.Value, cancellationToken);
                await EventAuthorization.EnsureCommunityAdminAsync(
                    _context, _currentUser, communityId, cancellationToken);
            }
            else
            {
                throw new ForbiddenException();
            }
        }

        if (booking.Status == BookingStatus.Cancelled)
            return Unit.Value;

        await _context.ExecuteInTransactionAsync(async ct =>
        {
            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = _dateTime.UtcNow;
            booking.UpdatedBy = userId;
            _context.Update(booking);

            if (booking.GameId.HasValue)
            {
                var game = await _context.Games.FirstAsync(g => g.Id == booking.GameId, ct);
                if (game.Status == GameStatus.Full || game.Status == GameStatus.Open)
                {
                    game.AvailableSlots += 1;
                    game.Status = GameStatus.Open;
                    _context.Update(game);
                }
            }
            else if (booking.EventBatchId.HasValue)
            {
                var batch = await _context.EventBatches.FirstAsync(b => b.Id == booking.EventBatchId, ct);
                var confirmed = await EventBatchCapacity.GetActiveCountAsync(_context, batch.Id, _dateTime.UtcNow, ct);
                EventBatchCapacity.RefreshBatchStatus(batch, Math.Max(0, confirmed - 1));
                _context.Update(batch);
            }

            await _context.SaveChangesAsync(ct);
        }, cancellationToken);

        await _mediator.Publish(new BookingCancelledNotification(
            booking.Id, booking.GameId, booking.EventBatchId, booking.UserId), cancellationToken);

        return Unit.Value;
    }
}
