using MediatR;

namespace SportsCommunity.Application.Features.Communities.Commands.DeleteCommunity;

public record DeleteCommunityCommand(Guid Id) : IRequest<Unit>;
