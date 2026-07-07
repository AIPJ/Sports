using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;

namespace SportsCommunity.Application.Features.Events.Queries.GetEventById;

public class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, EventSessionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetEventByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<EventSessionDto> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
    {
        var session = await _context.EventSessions
            .Include(e => e.Community)
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken)
            ?? throw new NotFoundException("EventSession", request.EventId);

        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, session.CommunityId, cancellationToken);

        return EventMapping.ToSessionDto(session, session.Community.Name);
    }
}
