using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Domain.Entities;

public class EventBatch : AuditableEntity
{
    public Guid EventTimeSlotId { get; set; }
    public string BatchName { get; set; } = string.Empty;
    public string SkillLevel { get; set; } = string.Empty;
    public string? GenderRestriction { get; set; }
    public int? AgeMin { get; set; }
    public int? AgeMax { get; set; }
    public decimal PricePerPlayer { get; set; }
    public int MaxSlots { get; set; }
    public bool WaitlistEnabled { get; set; }
    public int WaitlistLimit { get; set; }
    public DateTime? BookingOpenAt { get; set; }
    public DateTime? BookingCloseAt { get; set; }
    public string? Notes { get; set; }
    public int DisplayOrder { get; set; }
    public EventBatchStatus Status { get; set; } = EventBatchStatus.Open;

    /// <summary>
    /// Optimistic-lock counter used to serialize concurrent bookings against this batch.
    /// Bumped atomically whenever a slot is claimed.
    /// </summary>
    public int Version { get; set; }

    public EventTimeSlot EventTimeSlot { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = [];
    public ICollection<WaitlistEntry> WaitlistEntries { get; set; } = [];
}
