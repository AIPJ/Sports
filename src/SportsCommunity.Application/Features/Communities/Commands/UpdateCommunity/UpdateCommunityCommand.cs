using MediatR;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Commands.UpdateCommunity;

public record UpdateCommunityCommand(
    Guid Id,
    string Name,
    string Description,
    string? LogoUrl,
    string SportType,
    string City,
    string Address,
    double? Latitude,
    double? Longitude,
    string Visibility) : IRequest<CommunityDto>;
