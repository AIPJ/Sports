namespace SportsCommunity.Application.Common.Interfaces;

public interface ICashfreeService
{
    Task<CashfreeOrderResult> CreateOrderAsync(
        CashfreeCreateOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<CashfreeOrderStatusResult> GetOrderStatusAsync(
        string orderId,
        CancellationToken cancellationToken = default);

    Task<CashfreeRefundResult> RefundPaymentAsync(
        string orderId,
        decimal amount,
        CancellationToken cancellationToken = default);
}

public record CashfreeCreateOrderRequest(
    decimal Amount,
    string Currency,
    string CustomerId,
    string CustomerName,
    string CustomerEmail,
    string CustomerPhone,
    string ReturnUrl,
    string OrderNote);

public record CashfreeOrderResult(
    string OrderId,
    string PaymentSessionId,
    decimal Amount,
    string Currency);

public record CashfreeOrderStatusResult(
    string OrderId,
    string OrderStatus,
    string? PaymentId);

public record CashfreeRefundResult(string RefundId, string OrderId, decimal Amount, string Status);
