using MediatR;
using SportsCommunity.Application.Features.Payments.DTOs;

namespace SportsCommunity.Application.Features.Payments.Commands.RefundPayment;

public record RefundPaymentCommand(Guid PaymentId, decimal? Amount = null) : IRequest<PaymentDto>;
