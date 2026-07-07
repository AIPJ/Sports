using SportsCommunity.Domain.Common;

namespace SportsCommunity.Domain.Entities;

public class EventTimeSlot : AuditableEntity
{
    public Guid EventSessionId { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? CourtName { get; set; }
    public string? Notes { get; set; }
    public int DisplayOrder { get; set; }

    public EventSession EventSession { get; set; } = null!;
    public ICollection<EventBatch> Batches { get; set; } = [];
}
