using MediatR;

namespace SportsCommunity.Application.Features.Communities.Commands.LeaveCommunity;

public record LeaveCommunityCommand(Guid CommunityId) : IRequest<Unit>;
