using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Queries.GetEventFullDetails;

public class GetEventFullDetailsQueryHandler : IRequestHandler<GetEventFullDetailsQuery, EventFullDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetEventFullDetailsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<EventFullDetailsDto> Handle(GetEventFullDetailsQuery request, CancellationToken cancellationToken)
    {
        var session = await _context.EventSessions
            .Include(e => e.Community)
            .Include(e => e.TimeSlots.OrderBy(t => t.DisplayOrder))
                .ThenInclude(t => t.Batches.OrderBy(b => b.DisplayOrder))
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken)
            ?? throw new NotFoundException("EventSession", request.EventId);

        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, session.CommunityId, cancellationToken);

        var batchIds = session.TimeSlots.SelectMany(t => t.Batches).Select(b => b.Id).ToList();
        var activeStatuses = new[] { BookingStatus.Pending, BookingStatus.Confirmed, BookingStatus.Waitlisted };
        var bookedCounts = await _context.Bookings
            .Where(b => b.EventBatchId != null && batchIds.Contains(b.EventBatchId.Value) &&
                        activeStatuses.Contains(b.Status))
            .GroupBy(b => b.EventBatchId!.Value)
            .Select(g => new { BatchId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.BatchId, x => x.Count, cancellationToken);

        var waitlistCounts = await _context.WaitlistEntries
            .Where(w => w.EventBatchId != null && batchIds.Contains(w.EventBatchId.Value) &&
                        w.Status == WaitlistStatus.Waiting)
            .GroupBy(w => w.EventBatchId!.Value)
            .Select(g => new { BatchId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.BatchId, x => x.Count, cancellationToken);

        var slots = session.TimeSlots
            .OrderBy(t => t.DisplayOrder)
            .Select(t => new EventTimeSlotDto(
                t.Id,
                t.EventSessionId,
                t.StartTime,
                t.EndTime,
                t.CourtName,
                t.Notes,
                t.DisplayOrder,
                t.Batches.OrderBy(b => b.DisplayOrder).Select(b =>
                {
                    bookedCounts.TryGetValue(b.Id, out var booked);
                    waitlistCounts.TryGetValue(b.Id, out var waitlist);
                    return EventMapping.ToBatchDto(b, booked, waitlist);
                }).ToList()))
            .ToList();

        return new EventFullDetailsDto(EventMapping.ToSessionDto(session, session.Community.Name), slots);
    }
}
