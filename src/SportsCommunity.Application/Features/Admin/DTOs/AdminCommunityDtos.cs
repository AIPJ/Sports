namespace SportsCommunity.Application.Features.Admin.DTOs;

public record CommunityAdminProfileDto(
    Guid Id,
    Guid UserId,
    Guid CommunityId,
    string DisplayName,
    string? Address,
    string? InstagramUrl,
    string? FacebookUrl,
    string? PhoneNumber,
    string? ContactEmail,
    string? AadhaarImageUrl,
    string? PanImageUrl);

public record MyAdminCommunityDto(
    Guid CommunityId,
    string CommunityName,
    string SportType,
    string City,
    string CommunityAddress,
    int MemberCount,
    CommunityAdminProfileDto Profile);

public record UpdateAdminProfileRequest(
    string DisplayName,
    string? Address,
    string? InstagramUrl,
    string? FacebookUrl,
    string? PhoneNumber,
    string? ContactEmail);
