using SportsCommunity.Domain.Common;

namespace SportsCommunity.Domain.Events;

public sealed class BookingCancelledEvent : IDomainEvent
{
    public Guid BookingId { get; init; }
    public Guid GameId { get; init; }
    public Guid UserId { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
