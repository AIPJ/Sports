using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Application.Features.Events.Queries.GetEventFullDetails;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Commands.DuplicateEvent;

public record DuplicateEventCommand(Guid EventId) : IRequest<EventFullDetailsDto>;

public class DuplicateEventCommandHandler : IRequestHandler<DuplicateEventCommand, EventFullDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IMediator _mediator;

    public DuplicateEventCommandHandler(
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

    public async Task<EventFullDetailsDto> Handle(DuplicateEventCommand request, CancellationToken cancellationToken)
    {
        var source = await _context.EventSessions
            .Include(e => e.TimeSlots)
                .ThenInclude(t => t.Batches)
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken)
            ?? throw new NotFoundException("EventSession", request.EventId);

        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, source.CommunityId, cancellationToken);

        var userId = _currentUser.UserId ?? throw new ForbiddenException();
        var clone = new EventSession
        {
            CommunityId = source.CommunityId,
            Title = $"{source.Title} (Copy)",
            Description = source.Description,
            SportType = source.SportType,
            VenueName = source.VenueName,
            VenueAddress = source.VenueAddress,
            City = source.City,
            Latitude = source.Latitude,
            Longitude = source.Longitude,
            EventDate = source.EventDate,
            Status = EventSessionStatus.Draft,
            Visibility = source.Visibility,
            CancellationPolicy = source.CancellationPolicy,
            BannerImageUrl = source.BannerImageUrl,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        foreach (var srcSlot in source.TimeSlots.OrderBy(s => s.DisplayOrder))
        {
            var slot = new EventTimeSlot
            {
                StartTime = srcSlot.StartTime,
                EndTime = srcSlot.EndTime,
                CourtName = srcSlot.CourtName,
                Notes = srcSlot.Notes,
                DisplayOrder = srcSlot.DisplayOrder,
                CreatedAt = _dateTime.UtcNow,
                CreatedBy = userId
            };

            foreach (var srcBatch in srcSlot.Batches.OrderBy(b => b.DisplayOrder))
            {
                slot.Batches.Add(new EventBatch
                {
                    BatchName = srcBatch.BatchName,
                    SkillLevel = srcBatch.SkillLevel,
                    GenderRestriction = srcBatch.GenderRestriction,
                    AgeMin = srcBatch.AgeMin,
                    AgeMax = srcBatch.AgeMax,
                    PricePerPlayer = srcBatch.PricePerPlayer,
                    MaxSlots = srcBatch.MaxSlots,
                    WaitlistEnabled = srcBatch.WaitlistEnabled,
                    WaitlistLimit = srcBatch.WaitlistLimit,
                    BookingOpenAt = srcBatch.BookingOpenAt,
                    BookingCloseAt = srcBatch.BookingCloseAt,
                    Notes = srcBatch.Notes,
                    DisplayOrder = srcBatch.DisplayOrder,
                    Status = EventBatchStatus.Open,
                    CreatedAt = _dateTime.UtcNow,
                    CreatedBy = userId
                });
            }

            clone.TimeSlots.Add(slot);
        }

        _context.Add(clone);
        await _context.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(new GetEventFullDetailsQuery(clone.Id), cancellationToken);
    }
}
