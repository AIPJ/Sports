using MediatR;
using SportsCommunity.Application.Features.Games.DTOs;

namespace SportsCommunity.Application.Features.Games.Commands.UpdateGame;

public record UpdateGameCommand(
    Guid Id,
    string Title,
    string Description,
    string Venue,
    DateOnly GameDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    decimal PricePerPlayer,
    int TotalSlots,
    string Status) : IRequest<GameDto>;
