using MediatR;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Queries.GetCommunityById;

public record GetCommunityByIdQuery(Guid Id) : IRequest<CommunityDto>;
