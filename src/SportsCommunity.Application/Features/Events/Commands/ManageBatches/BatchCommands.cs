using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Application.Features.Events.Queries.GetEventFullDetails;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Commands.ManageBatches;

public record CreateBatchCommand(
    Guid TimeSlotId,
    string BatchName,
    string SkillLevel,
    int MaxSlots,
    decimal PricePerPlayer,
    string? GenderRestriction,
    int? AgeMin,
    int? AgeMax,
    bool WaitlistEnabled,
    int WaitlistLimit,
    DateTime? BookingOpenAt,
    DateTime? BookingCloseAt,
    string? Notes,
    int DisplayOrder) : IRequest<EventFullDetailsDto>;

public class CreateBatchCommandHandler : IRequestHandler<CreateBatchCommand, EventFullDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IMediator _mediator;

    public CreateBatchCommandHandler(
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

    public async Task<EventFullDetailsDto> Handle(CreateBatchCommand request, CancellationToken cancellationToken)
    {
        if (request.MaxSlots <= 0)
            throw new ConflictException("Max slots must be greater than zero.");
        if (request.PricePerPlayer < 0)
            throw new ConflictException("Price cannot be negative.");
        if (request.WaitlistLimit < 0)
            throw new ConflictException("Waitlist limit cannot be negative.");

        var slot = await _context.EventTimeSlots
            .FirstOrDefaultAsync(t => t.Id == request.TimeSlotId, cancellationToken)
            ?? throw new NotFoundException("EventTimeSlot", request.TimeSlotId);

        var communityId = await EventAuthorization.GetCommunityIdForEventAsync(
            _context, slot.EventSessionId, cancellationToken);
        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, communityId, cancellationToken);

        var userId = _currentUser.UserId ?? throw new ForbiddenException();
        var batch = new EventBatch
        {
            EventTimeSlotId = request.TimeSlotId,
            BatchName = request.BatchName,
            SkillLevel = request.SkillLevel,
            GenderRestriction = request.GenderRestriction,
            AgeMin = request.AgeMin,
            AgeMax = request.AgeMax,
            PricePerPlayer = request.PricePerPlayer,
            MaxSlots = request.MaxSlots,
            WaitlistEnabled = request.WaitlistEnabled,
            WaitlistLimit = request.WaitlistLimit,
            BookingOpenAt = request.BookingOpenAt,
            BookingCloseAt = request.BookingCloseAt,
            Notes = request.Notes,
            DisplayOrder = request.DisplayOrder,
            Status = EventBatchStatus.Open,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Add(batch);
        await _context.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(new GetEventFullDetailsQuery(slot.EventSessionId), cancellationToken);
    }
}

public record UpdateBatchCommand(
    Guid BatchId,
    string BatchName,
    string SkillLevel,
    int MaxSlots,
    decimal PricePerPlayer,
    string? GenderRestriction,
    int? AgeMin,
    int? AgeMax,
    bool WaitlistEnabled,
    int WaitlistLimit,
    DateTime? BookingOpenAt,
    DateTime? BookingCloseAt,
    string? Notes,
    int DisplayOrder,
    string Status) : IRequest<EventFullDetailsDto>;

public class UpdateBatchCommandHandler : IRequestHandler<UpdateBatchCommand, EventFullDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IMediator _mediator;

    public UpdateBatchCommandHandler(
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

    public async Task<EventFullDetailsDto> Handle(UpdateBatchCommand request, CancellationToken cancellationToken)
    {
        if (request.MaxSlots <= 0)
            throw new ConflictException("Max slots must be greater than zero.");
        if (request.PricePerPlayer < 0)
            throw new ConflictException("Price cannot be negative.");

        var batch = await _context.EventBatches
            .Include(b => b.EventTimeSlot)
            .FirstOrDefaultAsync(b => b.Id == request.BatchId, cancellationToken)
            ?? throw new NotFoundException("EventBatch", request.BatchId);

        var communityId = await EventAuthorization.GetCommunityIdForEventAsync(
            _context, batch.EventTimeSlot.EventSessionId, cancellationToken);
        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, communityId, cancellationToken);

        var confirmed = await EventBatchCapacity.GetActiveCountAsync(
            _context, batch.Id, DateTime.UtcNow, cancellationToken);
        if (request.MaxSlots < confirmed)
            throw new ConflictException("Max slots cannot be less than current booked count.");

        batch.BatchName = request.BatchName;
        batch.SkillLevel = request.SkillLevel;
        batch.GenderRestriction = request.GenderRestriction;
        batch.AgeMin = request.AgeMin;
        batch.AgeMax = request.AgeMax;
        batch.PricePerPlayer = request.PricePerPlayer;
        batch.MaxSlots = request.MaxSlots;
        batch.WaitlistEnabled = request.WaitlistEnabled;
        batch.WaitlistLimit = request.WaitlistLimit;
        batch.BookingOpenAt = request.BookingOpenAt;
        batch.BookingCloseAt = request.BookingCloseAt;
        batch.Notes = request.Notes;
        batch.DisplayOrder = request.DisplayOrder;

        if (Enum.TryParse<EventBatchStatus>(request.Status, true, out var status))
            batch.Status = status;

        EventBatchCapacity.RefreshBatchStatus(batch, confirmed);
        batch.UpdatedAt = _dateTime.UtcNow;
        batch.UpdatedBy = _currentUser.UserId;

        _context.Update(batch);
        await _context.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(
            new GetEventFullDetailsQuery(batch.EventTimeSlot.EventSessionId), cancellationToken);
    }
}

public record DeleteBatchCommand(Guid BatchId) : IRequest<EventFullDetailsDto>;

public class DeleteBatchCommandHandler : IRequestHandler<DeleteBatchCommand, EventFullDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IMediator _mediator;

    public DeleteBatchCommandHandler(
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

    public async Task<EventFullDetailsDto> Handle(DeleteBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await _context.EventBatches
            .Include(b => b.EventTimeSlot)
            .FirstOrDefaultAsync(b => b.Id == request.BatchId, cancellationToken)
            ?? throw new NotFoundException("EventBatch", request.BatchId);

        var communityId = await EventAuthorization.GetCommunityIdForEventAsync(
            _context, batch.EventTimeSlot.EventSessionId, cancellationToken);
        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, communityId, cancellationToken);

        var hasBookings = await _context.Bookings.AnyAsync(
            b => b.EventBatchId == batch.Id, cancellationToken);
        if (hasBookings)
            throw new ConflictException("Cannot delete a batch that has bookings.");

        var eventId = batch.EventTimeSlot.EventSessionId;
        _context.Remove(batch);
        await _context.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(new GetEventFullDetailsQuery(eventId), cancellationToken);
    }
}
