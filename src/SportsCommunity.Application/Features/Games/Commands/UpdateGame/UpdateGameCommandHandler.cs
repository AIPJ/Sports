using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Games.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Games.Commands.UpdateGame;

public class UpdateGameCommandHandler : IRequestHandler<UpdateGameCommand, GameDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public UpdateGameCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<GameDto> Handle(UpdateGameCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var game = await _context.Games
            .FirstOrDefaultAsync(g => g.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Game), request.Id);

        var community = await _context.Communities
            .FirstAsync(c => c.Id == game.CommunityId, cancellationToken);

        var isAdmin = await _context.CommunityMembers.AnyAsync(
            m => m.CommunityId == game.CommunityId && m.UserId == userId &&
                 (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator),
            cancellationToken);

        if (!isAdmin && _currentUser.Role != "SuperAdmin")
            throw new ForbiddenException();

        var confirmedBookings = await _context.Bookings
            .CountAsync(b => b.GameId == game.Id && b.Status == BookingStatus.Confirmed, cancellationToken);

        if (request.TotalSlots < confirmedBookings)
            throw new ConflictException($"Cannot reduce slots below {confirmedBookings} confirmed bookings.");

        game.Title = request.Title;
        game.Description = request.Description;
        game.Venue = request.Venue;
        game.GameDate = request.GameDate;
        game.StartTime = request.StartTime;
        game.EndTime = request.EndTime;
        game.PricePerPlayer = request.PricePerPlayer;
        game.TotalSlots = request.TotalSlots;
        game.AvailableSlots = request.TotalSlots - confirmedBookings;
        game.Status = Enum.Parse<GameStatus>(request.Status, true);
        game.UpdatedAt = _dateTime.UtcNow;
        game.UpdatedBy = userId;

        _context.Update(game);
        await _context.SaveChangesAsync(cancellationToken);

        return new GameDto(
            game.Id, game.CommunityId, community.Name, game.Title, game.Description,
            game.Venue, community.City, community.SportType.ToString(),
            game.GameDate, game.StartTime, game.EndTime, game.PricePerPlayer,
            game.TotalSlots, game.AvailableSlots, game.Status.ToString());
    }
}
