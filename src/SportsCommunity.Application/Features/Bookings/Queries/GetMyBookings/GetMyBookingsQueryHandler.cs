using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Bookings.DTOs;

namespace SportsCommunity.Application.Features.Bookings.Queries.GetMyBookings;

public class GetMyBookingsQueryHandler : IRequestHandler<GetMyBookingsQuery, IReadOnlyList<BookingDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetMyBookingsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<BookingDto>> Handle(
        GetMyBookingsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var legacy = await _context.Bookings
            .Where(b => b.UserId == userId && b.GameId != null)
            .Select(b => new BookingDto(
                b.Id, b.GameId, null, b.Game!.Title, b.Game.GameDate, b.Game.StartTime,
                b.Game.Venue, b.UserId, b.Status.ToString(), b.Amount, b.BookingDate))
            .ToListAsync(cancellationToken);

        var batchBookings = await _context.Bookings
            .Where(b => b.UserId == userId && b.EventBatchId != null)
            .Select(b => new BookingDto(
                b.Id, null, b.EventBatchId, b.EventBatch!.BatchName,
                b.EventBatch.EventTimeSlot.EventSession.EventDate,
                b.EventBatch.EventTimeSlot.StartTime,
                b.EventBatch.EventTimeSlot.EventSession.VenueName,
                b.UserId, b.Status.ToString(), b.Amount, b.BookingDate))
            .ToListAsync(cancellationToken);

        return legacy.Concat(batchBookings)
            .OrderByDescending(b => b.BookingDate)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();
    }
}
