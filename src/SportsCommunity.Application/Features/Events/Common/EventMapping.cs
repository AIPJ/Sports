using SportsCommunity.Application.Features.Events.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Events.Common;

public static class EventMapping
{
    public static EventSessionDto ToSessionDto(
        Domain.Entities.EventSession session,
        string communityName)
        => new(
            session.Id,
            session.CommunityId,
            communityName,
            session.Title,
            session.Description,
            session.SportType.ToString(),
            session.VenueName,
            session.VenueAddress,
            session.City,
            session.Latitude,
            session.Longitude,
            session.EventDate,
            session.Status.ToString(),
            session.Visibility.ToString(),
            session.CancellationPolicy,
            session.BannerImageUrl,
            session.CreatedAt);

    public static EventBatchDto ToBatchDto(
        Domain.Entities.EventBatch batch,
        int bookedCount,
        int waitlistCount)
        => new(
            batch.Id,
            batch.EventTimeSlotId,
            batch.BatchName,
            batch.SkillLevel,
            batch.GenderRestriction,
            batch.AgeMin,
            batch.AgeMax,
            batch.PricePerPlayer,
            batch.MaxSlots,
            bookedCount,
            waitlistCount,
            batch.WaitlistEnabled,
            batch.WaitlistLimit,
            batch.BookingOpenAt,
            batch.BookingCloseAt,
            batch.Notes,
            batch.DisplayOrder,
            batch.Status.ToString());

    public static SportType ParseSportType(string sportType)
        => Enum.TryParse<SportType>(sportType, true, out var parsed)
            ? parsed
            : throw new ArgumentException($"Invalid sport type: {sportType}");

    public static CommunityVisibility ParseVisibility(string visibility)
        => Enum.TryParse<CommunityVisibility>(visibility, true, out var parsed)
            ? parsed
            : CommunityVisibility.Public;
}
