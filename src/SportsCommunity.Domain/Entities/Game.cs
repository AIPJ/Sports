using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Domain.Entities;

public class Game : AuditableEntity
{
    public Guid CommunityId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public DateOnly GameDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public decimal PricePerPlayer { get; set; }
    public int TotalSlots { get; set; }
    public int AvailableSlots { get; set; }
    public GameStatus Status { get; set; } = GameStatus.Open;

    public Community Community { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = [];
    public ICollection<WaitlistEntry> WaitlistEntries { get; set; } = [];

    public bool HasAvailableSlots => AvailableSlots > 0 && Status == GameStatus.Open;
}
