using MediatR;
using SportsCommunity.Application.Features.Payments.DTOs;

namespace SportsCommunity.Application.Features.Payments.Commands.ConfirmCashfreePayment;

public record ConfirmCashfreePaymentCommand(string OrderId) : IRequest<PaymentDto>;
