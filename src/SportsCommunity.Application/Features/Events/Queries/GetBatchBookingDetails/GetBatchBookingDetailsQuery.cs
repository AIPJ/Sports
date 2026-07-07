using MediatR;
using SportsCommunity.Application.Features.Events.DTOs;

namespace SportsCommunity.Application.Features.Events.Queries.GetBatchBookingDetails;

public record GetBatchBookingDetailsQuery(Guid BatchId) : IRequest<BatchBookingDetailsDto>;
