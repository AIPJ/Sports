using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Domain.Entities;

public class CommunityMember : AuditableEntity
{
    public Guid CommunityId { get; set; }
    public Guid UserId { get; set; }
    public CommunityRole Role { get; set; } = CommunityRole.Member;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public Community Community { get; set; } = null!;
    public User User { get; set; } = null!;
}
