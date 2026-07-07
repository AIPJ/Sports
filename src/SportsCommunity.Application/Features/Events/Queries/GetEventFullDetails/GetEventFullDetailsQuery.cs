using MediatR;
using SportsCommunity.Application.Features.Events.DTOs;

namespace SportsCommunity.Application.Features.Events.Queries.GetEventFullDetails;

public record GetEventFullDetailsQuery(Guid EventId) : IRequest<EventFullDetailsDto>;
