using MediatR;
using SportsCommunity.Application.Common.Models;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Queries.GetCommunities;

public record GetCommunitiesQuery(
    string? Search = null,
    string? SportType = null,
    string? City = null,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<PaginatedList<CommunityDto>>;
