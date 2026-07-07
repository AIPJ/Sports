namespace SportsCommunity.Application.Features.Events.DTOs;

public record PublicEventListItemDto(
    Guid EventId,
    Guid CommunityId,
    string CommunityName,
    string Title,
    string SportType,
    string VenueName,
    string City,
    DateOnly EventDate,
    string Status,
    IReadOnlyList<PublicBatchListItemDto> Batches,
    double? DistanceKm = null);

public record PublicBatchListItemDto(
    Guid BatchId,
    Guid TimeSlotId,
    string BatchName,
    string SkillLevel,
    TimeOnly StartTime,
    TimeOnly EndTime,
    decimal PricePerPlayer,
    int MaxSlots,
    int BookedCount,
    int AvailableSlots,
    string Status,
    bool WaitlistEnabled);

public record BatchBookingDetailsDto(
    Guid BatchId,
    Guid EventId,
    string EventTitle,
    string SportType,
    string CommunityName,
    string VenueName,
    string VenueAddress,
    string City,
    DateOnly EventDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string BatchName,
    string SkillLevel,
    decimal PricePerPlayer,
    int MaxSlots,
    int BookedCount,
    int AvailableSlots,
    string Status,
    bool WaitlistEnabled);
