using MediatR;
using SportsCommunity.Application.Features.Games.DTOs;

namespace SportsCommunity.Application.Features.Games.Commands.CreateGame;

public record CreateGameCommand(
    Guid CommunityId,
    string Title,
    string Description,
    string Venue,
    DateOnly GameDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    decimal PricePerPlayer,
    int TotalSlots) : IRequest<GameDto>;
