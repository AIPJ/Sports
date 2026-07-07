using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Application.Features.Events.Queries.GetEventFullDetails;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Commands.ManageTimeSlots;

public record CreateTimeSlotCommand(
    Guid EventId,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string? CourtName,
    string? Notes,
    int DisplayOrder) : IRequest<EventFullDetailsDto>;

public class CreateTimeSlotCommandHandler : IRequestHandler<CreateTimeSlotCommand, EventFullDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IMediator _mediator;

    public CreateTimeSlotCommandHandler(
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

    public async Task<EventFullDetailsDto> Handle(CreateTimeSlotCommand request, CancellationToken cancellationToken)
    {
        if (request.StartTime >= request.EndTime)
            throw new ConflictException("Start time must be before end time.");

        var communityId = await EventAuthorization.GetCommunityIdForEventAsync(
            _context, request.EventId, cancellationToken);
        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, communityId, cancellationToken);

        var userId = _currentUser.UserId ?? throw new ForbiddenException();
        var slot = new EventTimeSlot
        {
            EventSessionId = request.EventId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            CourtName = request.CourtName,
            Notes = request.Notes,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Add(slot);
        await _context.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(new GetEventFullDetailsQuery(request.EventId), cancellationToken);
    }
}

public record UpdateTimeSlotCommand(
    Guid TimeSlotId,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string? CourtName,
    string? Notes,
    int DisplayOrder) : IRequest<EventFullDetailsDto>;

public class UpdateTimeSlotCommandHandler : IRequestHandler<UpdateTimeSlotCommand, EventFullDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IMediator _mediator;

    public UpdateTimeSlotCommandHandler(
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

    public async Task<EventFullDetailsDto> Handle(UpdateTimeSlotCommand request, CancellationToken cancellationToken)
    {
        if (request.StartTime >= request.EndTime)
            throw new ConflictException("Start time must be before end time.");

        var slot = await _context.EventTimeSlots
            .FirstOrDefaultAsync(t => t.Id == request.TimeSlotId, cancellationToken)
            ?? throw new NotFoundException("EventTimeSlot", request.TimeSlotId);

        var communityId = await EventAuthorization.GetCommunityIdForEventAsync(
            _context, slot.EventSessionId, cancellationToken);
        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, communityId, cancellationToken);

        slot.StartTime = request.StartTime;
        slot.EndTime = request.EndTime;
        slot.CourtName = request.CourtName;
        slot.Notes = request.Notes;
        slot.DisplayOrder = request.DisplayOrder;
        slot.UpdatedAt = _dateTime.UtcNow;
        slot.UpdatedBy = _currentUser.UserId;

        _context.Update(slot);
        await _context.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(new GetEventFullDetailsQuery(slot.EventSessionId), cancellationToken);
    }
}

public record DeleteTimeSlotCommand(Guid TimeSlotId) : IRequest<EventFullDetailsDto>;

public class DeleteTimeSlotCommandHandler : IRequestHandler<DeleteTimeSlotCommand, EventFullDetailsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IMediator _mediator;

    public DeleteTimeSlotCommandHandler(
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

    public async Task<EventFullDetailsDto> Handle(DeleteTimeSlotCommand request, CancellationToken cancellationToken)
    {
        var slot = await _context.EventTimeSlots
            .Include(t => t.Batches)
            .FirstOrDefaultAsync(t => t.Id == request.TimeSlotId, cancellationToken)
            ?? throw new NotFoundException("EventTimeSlot", request.TimeSlotId);

        var communityId = await EventAuthorization.GetCommunityIdForEventAsync(
            _context, slot.EventSessionId, cancellationToken);
        await EventAuthorization.EnsureCommunityAdminAsync(
            _context, _currentUser, communityId, cancellationToken);

        var hasBookings = await _context.Bookings.AnyAsync(
            b => slot.Batches.Select(x => x.Id).Contains(b.EventBatchId!.Value), cancellationToken);

        if (hasBookings)
            throw new ConflictException("Cannot delete a time slot that has bookings.");

        _context.Remove(slot);
        await _context.SaveChangesAsync(cancellationToken);

        return await _mediator.Send(new GetEventFullDetailsQuery(slot.EventSessionId), cancellationToken);
    }
}
