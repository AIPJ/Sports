using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Domain.Entities;

public class User : AuditableEntity
{
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Member;
    public bool IsActive { get; set; } = true;
    public bool IsPhoneVerified { get; set; }
    public string? OtpCode { get; set; }
    public DateTime? OtpExpiresAt { get; set; }
    public string? PasswordResetEmailOtp { get; set; }
    public string? PasswordResetPhoneOtp { get; set; }
    public DateTime? PasswordResetOtpExpiresAt { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiresAt { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<CommunityMember> CommunityMemberships { get; set; } = [];
    public ICollection<Booking> Bookings { get; set; } = [];
    public ICollection<WaitlistEntry> WaitlistEntries { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}".Trim();
}
