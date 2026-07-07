namespace SportsCommunity.Application.Features.Events.DTOs;

public record EventBatchInputDto(
    string BatchName,
    string SkillLevel,
    int MaxSlots,
    decimal PricePerPlayer,
    string? GenderRestriction = null,
    int? AgeMin = null,
    int? AgeMax = null,
    bool WaitlistEnabled = false,
    int WaitlistLimit = 0,
    DateTime? BookingOpenAt = null,
    DateTime? BookingCloseAt = null,
    string? Notes = null,
    int DisplayOrder = 0);

public record EventTimeSlotInputDto(
    TimeOnly StartTime,
    TimeOnly EndTime,
    string? CourtName,
    string? Notes,
    int DisplayOrder,
    IList<EventBatchInputDto> Batches);

public record CreateEventRequest(
    Guid CommunityId,
    string Title,
    string Description,
    string SportType,
    string VenueName,
    string VenueAddress,
    string City,
    double? Latitude,
    double? Longitude,
    DateOnly EventDate,
    string Visibility,
    string? CancellationPolicy,
    string? BannerImageUrl,
    IList<EventTimeSlotInputDto> TimeSlots);

public record UpdateEventRequest(
    string Title,
    string Description,
    string SportType,
    string VenueName,
    string VenueAddress,
    string City,
    double? Latitude,
    double? Longitude,
    DateOnly EventDate,
    string Visibility,
    string? CancellationPolicy,
    string? BannerImageUrl);

public record EventSessionDto(
    Guid Id,
    Guid CommunityId,
    string CommunityName,
    string Title,
    string Description,
    string SportType,
    string VenueName,
    string VenueAddress,
    string City,
    double? Latitude,
    double? Longitude,
    DateOnly EventDate,
    string Status,
    string Visibility,
    string? CancellationPolicy,
    string? BannerImageUrl,
    DateTime CreatedAt);

public record EventBatchDto(
    Guid Id,
    Guid EventTimeSlotId,
    string BatchName,
    string SkillLevel,
    string? GenderRestriction,
    int? AgeMin,
    int? AgeMax,
    decimal PricePerPlayer,
    int MaxSlots,
    int BookedCount,
    int WaitlistCount,
    bool WaitlistEnabled,
    int WaitlistLimit,
    DateTime? BookingOpenAt,
    DateTime? BookingCloseAt,
    string? Notes,
    int DisplayOrder,
    string Status);

public record EventTimeSlotDto(
    Guid Id,
    Guid EventSessionId,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string? CourtName,
    string? Notes,
    int DisplayOrder,
    IList<EventBatchDto> Batches);

public record EventFullDetailsDto(
    EventSessionDto Session,
    IList<EventTimeSlotDto> TimeSlots);

public record AdminEventListItemDto(
    Guid Id,
    Guid CommunityId,
    string Title,
    string SportType,
    string VenueName,
    DateOnly EventDate,
    string Status,
    TimeOnly? StartTime,
    int BookedCount,
    int Capacity);

public record CreateTimeSlotRequest(
    TimeOnly StartTime,
    TimeOnly EndTime,
    string? CourtName,
    string? Notes,
    int DisplayOrder);

public record UpdateTimeSlotRequest(
    TimeOnly StartTime,
    TimeOnly EndTime,
    string? CourtName,
    string? Notes,
    int DisplayOrder);

public record CreateBatchRequest(
    string BatchName,
    string SkillLevel,
    int MaxSlots,
    decimal PricePerPlayer,
    string? GenderRestriction,
    int? AgeMin,
    int? AgeMax,
    bool WaitlistEnabled,
    int WaitlistLimit,
    DateTime? BookingOpenAt,
    DateTime? BookingCloseAt,
    string? Notes,
    int DisplayOrder);

public record UpdateBatchRequest(
    string BatchName,
    string SkillLevel,
    int MaxSlots,
    decimal PricePerPlayer,
    string? GenderRestriction,
    int? AgeMin,
    int? AgeMax,
    bool WaitlistEnabled,
    int WaitlistLimit,
    DateTime? BookingOpenAt,
    DateTime? BookingCloseAt,
    string? Notes,
    int DisplayOrder,
    string Status);
