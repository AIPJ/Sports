using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Waitlist.DTOs;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Waitlist.Commands.JoinWaitlist;

public class JoinWaitlistCommandHandler : IRequestHandler<JoinWaitlistCommand, WaitlistEntryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public JoinWaitlistCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<WaitlistEntryDto> Handle(JoinWaitlistCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var game = await _context.Games
            .FirstOrDefaultAsync(g => g.Id == request.GameId, cancellationToken)
            ?? throw new NotFoundException(nameof(Game), request.GameId);

        if (game.Status != GameStatus.Full && game.AvailableSlots > 0)
            throw new ConflictException("Game has available slots. Book directly instead.");

        var onWaitlist = await _context.WaitlistEntries.AnyAsync(
            w => w.GameId == request.GameId && w.UserId == userId && !w.IsPromoted, cancellationToken);

        if (onWaitlist)
            throw new ConflictException("You are already on the waitlist.");

        var position = await _context.WaitlistEntries
            .CountAsync(w => w.GameId == request.GameId && !w.IsPromoted, cancellationToken) + 1;

        var user = await _context.Users.FirstAsync(u => u.Id == userId, cancellationToken);

        var entry = new WaitlistEntry
        {
            GameId = request.GameId,
            UserId = userId,
            QueuePosition = position,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);

        return new WaitlistEntryDto(
            entry.Id, entry.GameId, null, userId, user.FullName,
            entry.QueuePosition, false, entry.CreatedAt);
    }
}
