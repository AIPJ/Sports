using MediatR;

namespace SportsCommunity.Application.Features.Games.Commands.DeleteGame;

public record DeleteGameCommand(Guid Id) : IRequest<Unit>;
