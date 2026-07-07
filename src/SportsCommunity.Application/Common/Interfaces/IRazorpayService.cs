namespace SportsCommunity.Application.Common.Interfaces;

public interface IRazorpayService
{
    Task<RazorpayOrderResult> CreateOrderAsync(decimal amount, string currency, string receipt, CancellationToken cancellationToken = default);
    bool VerifyPaymentSignature(string orderId, string paymentId, string signature);
    Task<RazorpayRefundResult> RefundPaymentAsync(string paymentId, decimal amount, CancellationToken cancellationToken = default);
}

public record RazorpayOrderResult(string OrderId, decimal Amount, string Currency, string Receipt);
public record RazorpayRefundResult(string RefundId, string PaymentId, decimal Amount, string Status);
