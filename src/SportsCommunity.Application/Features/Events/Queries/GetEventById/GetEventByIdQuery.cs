using MediatR;
using SportsCommunity.Application.Features.Events.DTOs;

namespace SportsCommunity.Application.Features.Events.Queries.GetEventById;

public record GetEventByIdQuery(Guid EventId) : IRequest<EventSessionDto>;
