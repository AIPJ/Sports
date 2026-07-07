using SportsCommunity.Domain.Common;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Domain.Entities;

public class Booking : AuditableEntity
{
    public Guid? GameId { get; set; }
    public Guid? EventBatchId { get; set; }
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    public Game? Game { get; set; }
    public EventBatch? EventBatch { get; set; }
    public User User { get; set; } = null!;
    public Payment? Payment { get; set; }
}
