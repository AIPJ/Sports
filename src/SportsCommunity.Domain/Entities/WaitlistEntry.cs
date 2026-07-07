using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Domain.Entities;

public class WaitlistEntry : AuditableEntity
{
    public Guid? GameId { get; set; }
    public Guid? EventBatchId { get; set; }
    public Guid UserId { get; set; }
    public int QueuePosition { get; set; }
    public WaitlistStatus Status { get; set; } = WaitlistStatus.Waiting;
    public bool IsPromoted { get; set; }
    public DateTime? PromotedAt { get; set; }

    public Game? Game { get; set; }
    public EventBatch? EventBatch { get; set; }
    public User User { get; set; } = null!;
}
