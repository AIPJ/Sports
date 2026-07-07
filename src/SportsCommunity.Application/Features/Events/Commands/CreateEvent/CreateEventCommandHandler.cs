using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Application.Features.Events.Queries.GetEventFullDetails;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Commands.CreateEvent;

public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, EventFullDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IMediator _mediator;

    public CreateEventCommandHandler(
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

    public async Task<EventFullDetailsDto> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, request.CommunityId, cancellationToken);

        var community = await _context.Communities
            .FirstOrDefaultAsync(c => c.Id == request.CommunityId, cancellationToken)
            ?? throw new NotFoundException(nameof(Community), request.CommunityId);

        ValidateDisplayOrders(request.TimeSlots);

        var userId = _currentUser.UserId ?? throw new ForbiddenException();
        var session = new EventSession
        {
            CommunityId = request.CommunityId,
            Title = request.Title,
            Description = request.Description,
            SportType = EventMapping.ParseSportType(request.SportType),
            VenueName = request.VenueName,
            VenueAddress = request.VenueAddress,
            City = request.City,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            EventDate = request.EventDate,
            Status = EventSessionStatus.Draft,
            Visibility = EventMapping.ParseVisibility(request.Visibility),
            CancellationPolicy = request.CancellationPolicy,
            BannerImageUrl = request.BannerImageUrl,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        foreach (var slotInput in request.TimeSlots.OrderBy(s => s.DisplayOrder))
        {
            var slot = new EventTimeSlot
            {
                StartTime = slotInput.StartTime,
                EndTime = slotInput.EndTime,
                CourtName = slotInput.CourtName,
                Notes = slotInput.Notes,
                DisplayOrder = slotInput.DisplayOrder,
                CreatedAt = _dateTime.UtcNow,
                CreatedBy = userId
            };

            foreach (var batchInput in slotInput.Batches.OrderBy(b => b.DisplayOrder))
            {
                ValidateBookingCloseAt(request.EventDate, slotInput.EndTime, batchInput.BookingCloseAt);

                slot.Batches.Add(new EventBatch
                {
                    BatchName = batchInput.BatchName,
                    SkillLevel = batchInput.SkillLevel,
                    GenderRestriction = batchInput.GenderRestriction,
                    AgeMin = batchInput.AgeMin,
                    AgeMax = batchInput.AgeMax,
                    PricePerPlayer = batchInput.PricePerPlayer,
                    MaxSlots = batchInput.MaxSlots,
                    WaitlistEnabled = batchInput.WaitlistEnabled,
                    WaitlistLimit = batchInput.WaitlistLimit,
                    BookingOpenAt = batchInput.BookingOpenAt,
                    BookingCloseAt = batchInput.BookingCloseAt,
                    Notes = batchInput.Notes,
                    DisplayOrder = batchInput.DisplayOrder,
                    Status = EventBatchStatus.Open,
                    CreatedAt = _dateTime.UtcNow,
                    CreatedBy = userId
                });
            }

            session.TimeSlots.Add(slot);
        }

        _context.Add(session);
        await _context.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(new GetEventFullDetailsQuery(session.Id), cancellationToken);
    }

    private static void ValidateDisplayOrders(IList<EventTimeSlotInputDto> timeSlots)
    {
        var slotOrders = timeSlots.Select(s => s.DisplayOrder).ToList();
        if (slotOrders.Distinct().Count() != slotOrders.Count)
            throw new ConflictException("Time slot display orders must be unique.");

        foreach (var slot in timeSlots)
        {
            var batchOrders = slot.Batches.Select(b => b.DisplayOrder).ToList();
            if (batchOrders.Distinct().Count() != batchOrders.Count)
                throw new ConflictException("Batch display orders must be unique within each time slot.");
        }
    }

    private static void ValidateBookingCloseAt(DateOnly eventDate, TimeOnly slotEnd, DateTime? bookingCloseAt)
    {
        if (!bookingCloseAt.HasValue)
            return;

        var eventEnd = eventDate.ToDateTime(slotEnd, DateTimeKind.Utc);
        if (bookingCloseAt.Value > eventEnd.AddHours(1))
            throw new ConflictException("Booking close time cannot be after the event time slot ends.");
    }
}
