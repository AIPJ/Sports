using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Geo;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Queries.GetPublishedEvents;

public class GetPublishedEventsQueryHandler : IRequestHandler<GetPublishedEventsQuery, IReadOnlyList<PublicEventListItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMemberLocationService _memberLocation;

    public GetPublishedEventsQueryHandler(
        IApplicationDbContext context,
        IMemberLocationService memberLocation)
    {
        _context = context;
        _memberLocation = memberLocation;
    }

    public async Task<IReadOnlyList<PublicEventListItemDto>> Handle(
        GetPublishedEventsQuery request,
        CancellationToken cancellationToken)
    {
        var memberLocation = await _memberLocation.GetCurrentMemberLocationAsync(cancellationToken);

        var query = _context.EventSessions
            .AsNoTracking()
            .Include(e => e.Community)
            .Include(e => e.TimeSlots)
                .ThenInclude(t => t.Batches)
            .Where(e => e.Status == EventSessionStatus.Published);

        if (!string.IsNullOrWhiteSpace(request.SportType))
            query = query.Where(e => e.SportType.ToString() == request.SportType);

        if (!string.IsNullOrWhiteSpace(request.City))
            query = query.Where(e => e.City == request.City);

        var events = await query
            .OrderBy(e => e.EventDate)
            .ToListAsync(cancellationToken);

        var result = new List<PublicEventListItemDto>();

        foreach (var session in events)
        {
            var lat = session.Latitude ?? session.Community.Latitude;
            var lon = session.Longitude ?? session.Community.Longitude;

            double? distance = null;
            if (memberLocation is not null && lat.HasValue && lon.HasValue)
            {
                distance = Math.Round(
                    GeoDistance.HaversineKm(
                        memberLocation.Latitude, memberLocation.Longitude,
                        lat.Value, lon.Value),
                    1);

                if (distance > memberLocation.RadiusKm)
                    continue;
            }

            var batches = new List<PublicBatchListItemDto>();
            foreach (var slot in session.TimeSlots.OrderBy(t => t.DisplayOrder))
            {
                foreach (var batch in slot.Batches.OrderBy(b => b.DisplayOrder))
                {
                    var booked = await EventBatchCapacity.GetActiveCountAsync(_context, batch.Id, DateTime.UtcNow, cancellationToken);
                    batches.Add(new PublicBatchListItemDto(
                        batch.Id,
                        slot.Id,
                        batch.BatchName,
                        batch.SkillLevel.ToString(),
                        slot.StartTime,
                        slot.EndTime,
                        batch.PricePerPlayer,
                        batch.MaxSlots,
                        booked,
                        Math.Max(0, batch.MaxSlots - booked),
                        batch.Status.ToString(),
                        batch.WaitlistEnabled));
                }
            }

            if (batches.Count == 0)
                continue;

            result.Add(new PublicEventListItemDto(
                session.Id,
                session.CommunityId,
                session.Community.Name,
                session.Title,
                session.SportType.ToString(),
                session.VenueName,
                session.City,
                session.EventDate,
                session.Status.ToString(),
                batches,
                distance));
        }

        if (memberLocation is not null)
            result = result.OrderBy(e => e.DistanceKm ?? double.MaxValue).ToList();

        return result
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();
    }
}
