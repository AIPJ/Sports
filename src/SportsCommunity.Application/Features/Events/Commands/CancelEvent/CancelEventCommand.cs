using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Commands.CancelEvent;

public record CancelEventCommand(Guid EventId) : IRequest<EventSessionDto>;

public class CancelEventCommandHandler : IRequestHandler<CancelEventCommand, EventSessionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public CancelEventCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<EventSessionDto> Handle(CancelEventCommand request, CancellationToken cancellationToken)
    {
        var session = await _context.EventSessions
            .Include(e => e.Community)
            .Include(e => e.TimeSlots)
                .ThenInclude(t => t.Batches)
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken)
            ?? throw new NotFoundException("EventSession", request.EventId);

        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, session.CommunityId, cancellationToken);

        if (session.Status == EventSessionStatus.Cancelled)
            return EventMapping.ToSessionDto(session, session.Community.Name);

        session.Status = EventSessionStatus.Cancelled;
        session.UpdatedAt = _dateTime.UtcNow;
        session.UpdatedBy = _currentUser.UserId;

        foreach (var batch in session.TimeSlots.SelectMany(t => t.Batches))
        {
            if (batch.Status != EventBatchStatus.Cancelled)
            {
                batch.Status = EventBatchStatus.Cancelled;
                batch.UpdatedAt = _dateTime.UtcNow;
                batch.UpdatedBy = _currentUser.UserId;
            }
        }

        _context.Update(session);
        await _context.SaveChangesAsync(cancellationToken);

        return EventMapping.ToSessionDto(session, session.Community.Name);
    }
}
