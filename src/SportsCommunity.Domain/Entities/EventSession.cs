using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Domain.Entities;

public class EventSession : AuditableEntity
{
    public Guid CommunityId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public SportType SportType { get; set; }
    public string VenueName { get; set; } = string.Empty;
    public string VenueAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateOnly EventDate { get; set; }
    public EventSessionStatus Status { get; set; } = EventSessionStatus.Draft;
    public CommunityVisibility Visibility { get; set; } = CommunityVisibility.Public;
    public string? CancellationPolicy { get; set; }
    public string? BannerImageUrl { get; set; }

    public Community Community { get; set; } = null!;
    public ICollection<EventTimeSlot> TimeSlots { get; set; } = [];
}
