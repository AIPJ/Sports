using MediatR;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Commands.JoinCommunity;

public record JoinCommunityCommand(Guid CommunityId) : IRequest<CommunityMemberDto>;
