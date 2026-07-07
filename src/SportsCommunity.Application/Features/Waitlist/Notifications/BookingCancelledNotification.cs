using MediatR;

namespace SportsCommunity.Application.Features.Waitlist.Notifications;

public record BookingCancelledNotification(
    Guid BookingId,
    Guid? GameId,
    Guid? EventBatchId,
    Guid UserId) : INotification;
