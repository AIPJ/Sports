using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Admin.Common;
using SportsCommunity.Application.Features.Bookings.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Bookings.Queries.GetAdminBookings;

public record GetAdminBookingsQuery(
    string? Status = null,
    int PageNumber = 1,
    int PageSize = 100) : IRequest<IReadOnlyList<AdminBookingDto>>;

public class GetAdminBookingsQueryHandler : IRequestHandler<GetAdminBookingsQuery, IReadOnlyList<AdminBookingDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetAdminBookingsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<AdminBookingDto>> Handle(
        GetAdminBookingsQuery request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.Role is not ("CommunityAdmin" or "SuperAdmin"))
            throw new ForbiddenException();

        var communityId = await CommunityAdminScope.GetManagedCommunityIdAsync(
            _context, _currentUser, cancellationToken);

        BookingStatus? statusFilter = null;
        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<BookingStatus>(request.Status, true, out var parsed))
        {
            statusFilter = parsed;
        }

        var legacyQuery = _context.Bookings
            .AsNoTracking()
            .Where(b => b.GameId != null && b.Game!.CommunityId == communityId);

        if (statusFilter.HasValue)
            legacyQuery = legacyQuery.Where(b => b.Status == statusFilter.Value);

        var legacy = await legacyQuery
            .Select(b => new AdminBookingDto(
                b.Id,
                b.User.FullName,
                b.User.PhoneNumber,
                b.Game!.Title,
                b.Game.GameDate,
                b.Game.StartTime,
                b.Game.Venue,
                b.Status.ToString(),
                b.Amount,
                b.BookingDate))
            .ToListAsync(cancellationToken);

        var eventQuery = _context.Bookings
            .AsNoTracking()
            .Where(b => b.EventBatchId != null &&
                        b.EventBatch!.EventTimeSlot.EventSession.CommunityId == communityId);

        if (statusFilter.HasValue)
            eventQuery = eventQuery.Where(b => b.Status == statusFilter.Value);

        var eventBookings = await eventQuery
            .Select(b => new AdminBookingDto(
                b.Id,
                b.User.FullName,
                b.User.PhoneNumber,
                b.EventBatch!.EventTimeSlot.EventSession.Title,
                b.EventBatch.EventTimeSlot.EventSession.EventDate,
                b.EventBatch.EventTimeSlot.StartTime,
                b.EventBatch.EventTimeSlot.EventSession.VenueName,
                b.Status.ToString(),
                b.Amount,
                b.BookingDate))
            .ToListAsync(cancellationToken);

        return legacy.Concat(eventBookings)
            .OrderByDescending(b => b.BookingDate)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();
    }
}
