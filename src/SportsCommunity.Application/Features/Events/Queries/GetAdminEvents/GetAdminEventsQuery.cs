using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Admin.Common;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Queries.GetAdminEvents;

public record GetAdminEventsQuery(int PageNumber = 1, int PageSize = 50) : IRequest<IReadOnlyList<AdminEventListItemDto>>;

public class GetAdminEventsQueryHandler : IRequestHandler<GetAdminEventsQuery, IReadOnlyList<AdminEventListItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetAdminEventsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<AdminEventListItemDto>> Handle(
        GetAdminEventsQuery request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.Role is not ("CommunityAdmin" or "SuperAdmin"))
            throw new ForbiddenException();

        var communityId = await CommunityAdminScope.GetManagedCommunityIdAsync(
            _context, _currentUser, cancellationToken);

        var sessions = await _context.EventSessions
            .AsNoTracking()
            .Include(e => e.TimeSlots)
                .ThenInclude(t => t.Batches)
            .Where(e => e.CommunityId == communityId)
            .OrderByDescending(e => e.EventDate)
            .ThenByDescending(e => e.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var result = new List<AdminEventListItemDto>();

        foreach (var session in sessions)
        {
            var batches = session.TimeSlots.SelectMany(t => t.Batches).ToList();
            var capacity = batches.Sum(b => b.MaxSlots);
            var booked = 0;

            foreach (var batch in batches)
            {
                booked += await EventBatchCapacity.GetActiveCountAsync(
                    _context, batch.Id, DateTime.UtcNow, cancellationToken);
            }

            var firstSlot = session.TimeSlots.OrderBy(t => t.DisplayOrder).FirstOrDefault();

            result.Add(new AdminEventListItemDto(
                session.Id,
                session.CommunityId,
                session.Title,
                session.SportType.ToString(),
                session.VenueName,
                session.EventDate,
                session.Status.ToString(),
                firstSlot?.StartTime,
                booked,
                capacity));
        }

        return result;
    }
}
