using MediatR;
using SportsCommunity.Application.Features.Events.DTOs;

namespace SportsCommunity.Application.Features.Events.Commands.CreateEvent;

public record CreateEventCommand(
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
    IList<EventTimeSlotInputDto> TimeSlots) : IRequest<EventFullDetailsDto>;
