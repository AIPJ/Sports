namespace SportsCommunity.Application.Features.Communities.DTOs;

public record CommunityAdminAccountDto(
    string Email,
    string FullName,
    string? PhoneNumber);

public record CreateCommunityResultDto(
    CommunityDto Community,
    CommunityAdminAccountDto? AdminAccount);

public record AssignCommunityAdminRequest(
    string AdminEmail,
    string AdminPassword,
    string AdminFirstName,
    string? AdminLastName,
    string? AdminPhoneNumber);

public record AssignCommunityAdminResultDto(
    Guid CommunityId,
    string CommunityName,
    CommunityAdminAccountDto AdminAccount);
