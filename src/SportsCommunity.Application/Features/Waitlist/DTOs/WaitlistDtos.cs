namespace SportsCommunity.Application.Features.Waitlist.DTOs;

public record WaitlistEntryDto(
    Guid Id,
    Guid? GameId,
    Guid? EventBatchId,
    Guid UserId,
    string UserName,
    int QueuePosition,
    bool IsPromoted,
    DateTime CreatedAt);
