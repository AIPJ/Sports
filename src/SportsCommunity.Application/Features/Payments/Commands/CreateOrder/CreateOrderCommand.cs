using MediatR;
using SportsCommunity.Application.Features.Payments.DTOs;

namespace SportsCommunity.Application.Features.Payments.Commands.CreateOrder;

public record CreateOrderCommand(Guid BookingId) : IRequest<CreateOrderResponse>;
