using SportsCommunity.Domain.Common;

namespace SportsCommunity.Domain.Entities;

public class CommunityAdminProfile : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid CommunityId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? PhoneNumber { get; set; }
    public string? ContactEmail { get; set; }
    public string? AadhaarImageUrl { get; set; }
    public string? PanImageUrl { get; set; }

    public User User { get; set; } = null!;
    public Community Community { get; set; } = null!;
}
