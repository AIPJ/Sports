namespace SportsCommunity.Application.Features.Communities.DTOs;

public record CommunityDto(
    Guid Id,
    string Name,
    string Description,
    string? LogoUrl,
    string SportType,
    string City,
    string Address,
    double? Latitude,
    double? Longitude,
    string Visibility,
    Guid OwnerId,
    int MemberCount,
    DateTime CreatedAt,
    double? DistanceKm = null);

public record CommunityMemberDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string Email,
    string Role,
    DateTime JoinedAt);
