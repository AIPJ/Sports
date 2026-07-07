using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Games.DTOs;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Games.Commands.CreateGame;

public class CreateGameCommandHandler : IRequestHandler<CreateGameCommand, GameDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public CreateGameCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public async Task<GameDto> Handle(CreateGameCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var isAdmin = await _context.CommunityMembers.AnyAsync(
            m => m.CommunityId == request.CommunityId && m.UserId == userId &&
                 (m.Role == CommunityRole.Admin || m.Role == CommunityRole.Moderator),
            cancellationToken);

        if (!isAdmin && _currentUser.Role != "SuperAdmin")
            throw new ForbiddenException();

        var community = await _context.Communities
            .FirstOrDefaultAsync(c => c.Id == request.CommunityId, cancellationToken)
            ?? throw new NotFoundException(nameof(Community), request.CommunityId);

        var game = new Game
        {
            CommunityId = request.CommunityId,
            Title = request.Title,
            Description = request.Description,
            Venue = request.Venue,
            GameDate = request.GameDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            PricePerPlayer = request.PricePerPlayer,
            TotalSlots = request.TotalSlots,
            AvailableSlots = request.TotalSlots,
            Status = GameStatus.Open,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Add(game);
        await _context.SaveChangesAsync(cancellationToken);

        return new GameDto(
            game.Id, game.CommunityId, community.Name, game.Title, game.Description,
            game.Venue, community.City, community.SportType.ToString(),
            game.GameDate, game.StartTime, game.EndTime, game.PricePerPlayer,
            game.TotalSlots, game.AvailableSlots, game.Status.ToString());
    }
}
