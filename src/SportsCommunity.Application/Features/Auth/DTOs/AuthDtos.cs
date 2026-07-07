namespace SportsCommunity.Application.Features.Auth.DTOs;

public record AuthResponse(
    Guid UserId,
    string Email,
    string FullName,
    string Role,
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt);

public record UserDto(
    Guid Id,
    string Email,
    string? PhoneNumber,
    string FirstName,
    string LastName,
    string Role,
    bool IsPhoneVerified);

public record ForgotPasswordOtpResponse(
    string Message,
    string MaskedPhone,
    DateTime ExpiresAt,
    string? DevEmailOtp = null,
    string? DevPhoneOtp = null);

public record ForgotPasswordVerifyResponse(
    string ResetToken,
    DateTime ExpiresAt);

public record ForgotPasswordResetResponse(string Message);
