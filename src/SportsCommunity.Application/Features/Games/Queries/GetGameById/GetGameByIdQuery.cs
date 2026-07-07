using MediatR;
using SportsCommunity.Application.Features.Games.DTOs;

namespace SportsCommunity.Application.Features.Games.Queries.GetGameById;

public record GetGameByIdQuery(Guid Id) : IRequest<GameDto>;
