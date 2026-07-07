namespace SportsCommunity.Application.Features.Games.DTOs;

public record GameDto(
    Guid Id,
    Guid CommunityId,
    string CommunityName,
    string Title,
    string Description,
    string Venue,
    string City,
    string SportType,
    DateOnly GameDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    decimal PricePerPlayer,
    int TotalSlots,
    int AvailableSlots,
    string Status,
    double? DistanceKm = null);
