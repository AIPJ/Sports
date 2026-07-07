using MediatR;
using SportsCommunity.Application.Features.Communities.DTOs;

namespace SportsCommunity.Application.Features.Communities.Commands.AssignCommunityAdmin;

public record AssignCommunityAdminCommand(
    Guid CommunityId,
    string AdminEmail,
    string AdminPassword,
    string AdminFirstName,
    string? AdminLastName,
    string? AdminPhoneNumber) : IRequest<AssignCommunityAdminResultDto>;
