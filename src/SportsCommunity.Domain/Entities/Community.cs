using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Domain.Entities;

public class Community : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public SportType SportType { get; set; }
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public CommunityVisibility Visibility { get; set; } = CommunityVisibility.Public;
    public Guid OwnerId { get; set; }

    public User Owner { get; set; } = null!;
    public ICollection<CommunityMember> Members { get; set; } = [];
    public ICollection<Game> Games { get; set; } = [];
    public ICollection<EventSession> EventSessions { get; set; } = [];
}
