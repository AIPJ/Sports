using MediatR;
using SportsCommunity.Application.Features.Events.DTOs;

namespace SportsCommunity.Application.Features.Events.Commands.UpdateEvent;

public record UpdateEventCommand(
    Guid EventId,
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
    string? BannerImageUrl) : IRequest<EventSessionDto>;
