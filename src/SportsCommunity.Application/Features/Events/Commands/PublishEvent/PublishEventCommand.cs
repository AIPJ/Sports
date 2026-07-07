using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Commands.PublishEvent;

public record PublishEventCommand(Guid EventId) : IRequest<EventSessionDto>;

public class PublishEventCommandHandler : IRequestHandler<PublishEventCommand, EventSessionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public PublishEventCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<EventSessionDto> Handle(PublishEventCommand request, CancellationToken cancellationToken)
    {
        var session = await _context.EventSessions
            .Include(e => e.Community)
            .Include(e => e.TimeSlots)
                .ThenInclude(t => t.Batches)
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken)
            ?? throw new NotFoundException("EventSession", request.EventId);

        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, session.CommunityId, cancellationToken);

        if (session.Status != EventSessionStatus.Draft)
            throw new ConflictException("Only draft events can be published.");

        if (!session.TimeSlots.Any() || !session.TimeSlots.Any(t => t.Batches.Any()))
            throw new ConflictException("Event must have at least one time slot with at least one batch.");

        session.Status = EventSessionStatus.Published;
        session.UpdatedAt = _dateTime.UtcNow;
        session.UpdatedBy = _currentUser.UserId;

        _context.Update(session);
        await _context.SaveChangesAsync(cancellationToken);

        return EventMapping.ToSessionDto(session, session.Community.Name);
    }
}
