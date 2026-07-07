namespace SportsCommunity.Application.Features.Members.DTOs;

public record MemberProfileDto(
    Guid Id,
    Guid UserId,
    string? PhoneNumber,
    string DisplayName,
    DateOnly? DateOfBirth,
    string? AddressLine,
    string? State,
    string? Country,
    string? Pincode,
    IReadOnlyList<string> FavoriteSports,
    string? PlayLevel,
    string? Gender,
    string? Email,
    bool IsProfileComplete);

public record UpdateMemberProfileRequest(
    string DisplayName,
    DateOnly? DateOfBirth,
    string? AddressLine,
    string? State,
    string? Country,
    string? Pincode,
    IList<string>? FavoriteSports,
    string? PlayLevel,
    string? Gender,
    string? Email);
