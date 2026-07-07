namespace SportsCommunity.Application.Features.Payments.DTOs;

public record PaymentDto(
    Guid Id,
    Guid BookingId,
    decimal Amount,
    string Currency,
    string? GatewayOrderId,
    string? GatewayPaymentId,
    string Gateway,
    string Status);

public record CreateOrderResponse(
    Guid PaymentId,
    string Gateway,
    string OrderId,
    string? PaymentSessionId,
    decimal Amount,
    string Currency,
    string? ClientId,
    string Mode);

public record VerifyPaymentRequest(string RazorpayOrderId, string RazorpayPaymentId, string RazorpaySignature);

public record ConfirmCashfreePaymentRequest(string OrderId);
