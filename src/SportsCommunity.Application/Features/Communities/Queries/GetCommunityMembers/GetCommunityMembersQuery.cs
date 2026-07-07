using MediatR;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Queries.GetCommunityMembers;

public record GetCommunityMembersQuery(Guid CommunityId, int PageNumber = 1, int PageSize = 50)
    : IRequest<IReadOnlyList<CommunityMemberDto>>;
