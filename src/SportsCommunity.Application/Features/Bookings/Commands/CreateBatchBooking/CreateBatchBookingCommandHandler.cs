using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Bookings.DTOs;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Bookings.Commands.CreateBatchBooking;

public class CreateBatchBookingCommandHandler : IRequestHandler<CreateBatchBookingCommand, BookingDto>
{
    private const int MaxClaimAttempts = 5;

    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public CreateBatchBookingCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<BookingDto> Handle(CreateBatchBookingCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();
        Booking? booking = null;
        BatchSnapshot? snapshot = null;

        for (var attempt = 0; attempt < MaxClaimAttempts; attempt++)
        {
            var claimed = false;

            try
            {
                await _context.ExecuteInTransactionAsync(async ct =>
                {
                    var batch = await _context.EventBatches
                        .AsNoTracking()
                        .Include(b => b.EventTimeSlot)
                            .ThenInclude(t => t.EventSession)
                        .FirstOrDefaultAsync(b => b.Id == request.EventBatchId, ct)
                        ?? throw new NotFoundException("EventBatch", request.EventBatchId);

                    var session = batch.EventTimeSlot.EventSession;

                    if (session.Status != EventSessionStatus.Published)
                        throw new ConflictException("Event is not open for booking.");

                    if (batch.Status is EventBatchStatus.Full or EventBatchStatus.Cancelled or EventBatchStatus.Closed)
                        throw new ConflictException("This batch is not available for booking.");

                    if (!EventBatchCapacity.IsBookingWindowOpen(batch, _dateTime.UtcNow))
                        throw new ConflictException("Booking window is closed for this batch.");

                    var existing = await _context.Bookings.AnyAsync(
                        b => b.EventBatchId == request.EventBatchId && b.UserId == userId &&
                             (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Pending),
                        ct);

                    if (existing)
                        throw new ConflictException("You already have a booking for this batch.");

                    var activeCount = await EventBatchCapacity.GetActiveCountAsync(
                        _context, batch.Id, _dateTime.UtcNow, ct);

                    if (activeCount >= batch.MaxSlots)
                        throw new ConflictException("Batch is full. Join the waitlist instead.");

                    var newStatus = activeCount + 1 >= batch.MaxSlots
                        ? EventBatchStatus.Full
                        : EventBatchStatus.Open;

                    // Atomically claim a slot. The WHERE Version == batch.Version guard
                    // serializes concurrent bookings: only one transaction can bump a
                    // given version generation. The loser matches zero rows and retries
                    // with a fresh count, so the batch can never be overbooked.
                    var affected = await _context.EventBatches
                        .Where(b => b.Id == batch.Id && b.Version == batch.Version)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(b => b.Version, batch.Version + 1)
                            .SetProperty(b => b.Status, newStatus), ct);

                    if (affected == 0)
                        throw new ConcurrencyRetryException();

                    booking = new Booking
                    {
                        EventBatchId = request.EventBatchId,
                        UserId = userId,
                        Amount = batch.PricePerPlayer,
                        Status = BookingStatus.Pending,
                        BookingDate = _dateTime.UtcNow,
                        CreatedAt = _dateTime.UtcNow,
                        CreatedBy = userId
                    };

                    _context.Add(booking);
                    await _context.SaveChangesAsync(ct);

                    snapshot = new BatchSnapshot(
                        batch.BatchName,
                        session.EventDate,
                        batch.EventTimeSlot.StartTime,
                        session.VenueName);

                    claimed = true;
                }, cancellationToken);
            }
            catch (ConcurrencyRetryException)
            {
                // Lost the slot race — retry with a fresh read of the batch.
                continue;
            }

            if (claimed)
                break;
        }

        if (booking is null || snapshot is null)
            throw new ConflictException("Could not reserve a slot right now. Please try again.");

        return new BookingDto(
            booking.Id,
            null,
            request.EventBatchId,
            snapshot.BatchName,
            snapshot.EventDate,
            snapshot.StartTime,
            snapshot.VenueName,
            userId,
            booking.Status.ToString(),
            booking.Amount,
            booking.BookingDate);
    }

    private sealed record BatchSnapshot(string BatchName, DateOnly EventDate, TimeOnly StartTime, string VenueName);

    private sealed class ConcurrencyRetryException : Exception;
}
