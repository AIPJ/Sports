using MediatR;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Commands.CreateCommunity;

public record CreateCommunityCommand(
    string Name,
    string Description,
    string? LogoUrl,
    string SportType,
    string City,
    string Address,
    double? Latitude,
    double? Longitude,
    string Visibility = "Public",
    string? AdminEmail = null,
    string? AdminPassword = null,
    string? AdminFirstName = null,
    string? AdminLastName = null,
    string? AdminPhoneNumber = null) : IRequest<CreateCommunityResultDto>;
