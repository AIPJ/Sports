using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Domain.Entities;

public class MemberProfile : AuditableEntity
{
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public string? AddressLine { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? Pincode { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? FavoriteSports { get; set; }
    public PlayLevel? PlayLevel { get; set; }
    public Gender? Gender { get; set; }
    public string? Email { get; set; }

    public User User { get; set; } = null!;
}
