using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Commands.UpdateEvent;

public class UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, EventSessionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public UpdateEventCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<EventSessionDto> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
    {
        var session = await _context.EventSessions
            .Include(e => e.Community)
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken)
            ?? throw new NotFoundException("EventSession", request.EventId);

        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, session.CommunityId, cancellationToken);

        if (session.Status is EventSessionStatus.Cancelled or EventSessionStatus.Completed)
            throw new ConflictException("Cannot update a cancelled or completed event.");

        session.Title = request.Title;
        session.Description = request.Description;
        session.SportType = EventMapping.ParseSportType(request.SportType);
        session.VenueName = request.VenueName;
        session.VenueAddress = request.VenueAddress;
        session.City = request.City;
        session.Latitude = request.Latitude;
        session.Longitude = request.Longitude;
        session.EventDate = request.EventDate;
        session.Visibility = EventMapping.ParseVisibility(request.Visibility);
        session.CancellationPolicy = request.CancellationPolicy;
        session.BannerImageUrl = request.BannerImageUrl;
        session.UpdatedAt = _dateTime.UtcNow;
        session.UpdatedBy = _currentUser.UserId;

        _context.Update(session);
        await _context.SaveChangesAsync(cancellationToken);

        return EventMapping.ToSessionDto(session, session.Community.Name);
    }
}
