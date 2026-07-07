using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Events.Common;
using SportsCommunity.Application.Features.Waitlist.DTOs;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Waitlist.Commands.JoinBatchWaitlist;

public class JoinBatchWaitlistCommandHandler : IRequestHandler<JoinBatchWaitlistCommand, WaitlistEntryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public JoinBatchWaitlistCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<WaitlistEntryDto> Handle(JoinBatchWaitlistCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var batch = await _context.EventBatches
            .Include(b => b.EventTimeSlot)
                .ThenInclude(t => t.EventSession)
            .FirstOrDefaultAsync(b => b.Id == request.EventBatchId, cancellationToken)
            ?? throw new NotFoundException(nameof(EventBatch), request.EventBatchId);

        if (!batch.WaitlistEnabled)
            throw new ConflictException("Waitlist is not enabled for this batch.");

        var confirmed = await EventBatchCapacity.GetActiveCountAsync(_context, batch.Id, DateTime.UtcNow, cancellationToken);
        if (confirmed < batch.MaxSlots)
            throw new ConflictException("Batch has available slots. Book directly instead.");

        if (batch.Status == EventBatchStatus.Cancelled)
            throw new ConflictException("This batch is cancelled.");

        var currentWaitlist = await EventBatchCapacity.GetWaitlistCountAsync(
            _context, batch.Id, cancellationToken);
        if (batch.WaitlistLimit > 0 && currentWaitlist >= batch.WaitlistLimit)
            throw new ConflictException("Waitlist is full.");

        var onWaitlist = await _context.WaitlistEntries.AnyAsync(
            w => w.EventBatchId == request.EventBatchId && w.UserId == userId &&
                 w.Status == WaitlistStatus.Waiting,
            cancellationToken);

        if (onWaitlist)
            throw new ConflictException("You are already on the waitlist.");

        var position = currentWaitlist + 1;
        var user = await _context.Users.FirstAsync(u => u.Id == userId, cancellationToken);

        var entry = new WaitlistEntry
        {
            EventBatchId = request.EventBatchId,
            UserId = userId,
            QueuePosition = position,
            Status = WaitlistStatus.Waiting,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);

        return new WaitlistEntryDto(
            entry.Id, null, entry.EventBatchId, userId, user.FullName,
            entry.QueuePosition, false, entry.CreatedAt);
    }
}
