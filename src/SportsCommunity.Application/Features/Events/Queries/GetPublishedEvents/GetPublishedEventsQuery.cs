using MediatR;
using SportsCommunity.Application.Features.Events.DTOs;

namespace SportsCommunity.Application.Features.Events.Queries.GetPublishedEvents;

public record GetPublishedEventsQuery(
  string? SportType = null,
  string? City = null,
  int PageNumber = 1,
  int PageSize = 20) : IRequest<IReadOnlyList<PublicEventListItemDto>>;
