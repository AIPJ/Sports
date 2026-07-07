using MediatR;
using SportsCommunity.Application.Features.Payments.DTOs;

namespace SportsCommunity.Application.Features.Payments.Commands.VerifyPayment;

public record VerifyPaymentCommand(
    string RazorpayOrderId,
    string RazorpayPaymentId,
    string RazorpaySignature) : IRequest<PaymentDto>;
