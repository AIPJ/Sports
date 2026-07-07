namespace SportsCommunity.Application.Features.Bookings.DTOs;

public record BookingDto(
    Guid Id,
    Guid? GameId,
    Guid? EventBatchId,
    string Title,
    DateOnly GameDate,
    TimeOnly StartTime,
    string Venue,
    Guid UserId,
    string Status,
    decimal Amount,
    DateTime BookingDate);

public record AdminBookingDto(
    Guid Id,
    string MemberName,
    string? MemberPhone,
    string Title,
    DateOnly GameDate,
    TimeOnly StartTime,
    string Venue,
    string Status,
    decimal Amount,
    DateTime BookingDate);
