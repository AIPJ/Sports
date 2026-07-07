using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SportsCommunity.Application.Common.Interfaces;

namespace SportsCommunity.Infrastructure.Payments;

public class RazorpayService : IRazorpayService
{
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<RazorpayService> _logger;

    public RazorpayService(
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory,
        ILogger<RazorpayService> logger)
    {
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<RazorpayOrderResult> CreateOrderAsync(
        decimal amount, string currency, string receipt, CancellationToken cancellationToken = default)
    {
        var keyId = _configuration["Razorpay:KeyId"];
        var keySecret = _configuration["Razorpay:KeySecret"];

        if (string.IsNullOrEmpty(keyId) || string.IsNullOrEmpty(keySecret))
        {
            var mockOrderId = $"order_mock_{Guid.NewGuid():N}";
            _logger.LogWarning("Razorpay credentials not configured. Returning mock order {OrderId}", mockOrderId);
            return new RazorpayOrderResult(mockOrderId, amount, currency, receipt);
        }

        var client = _httpClientFactory.CreateClient("Razorpay");
        var authToken = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{keyId}:{keySecret}"));
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authToken);

        var payload = new
        {
            amount = (int)(amount * 100),
            currency,
            receipt,
            payment_capture = 1
        };

        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("orders", content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(json);
        var orderId = doc.RootElement.GetProperty("id").GetString()!;

        return new RazorpayOrderResult(orderId, amount, currency, receipt);
    }

    public bool VerifyPaymentSignature(string orderId, string paymentId, string signature)
    {
        var secret = _configuration["Razorpay:KeySecret"];
        if (string.IsNullOrEmpty(secret))
        {
            _logger.LogWarning("Razorpay secret not configured. Skipping signature verification (dev only).");
            return !string.IsNullOrEmpty(paymentId);
        }

        var payload = $"{orderId}|{paymentId}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        var expected = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        return expected == signature.ToLowerInvariant();
    }

    public async Task<RazorpayRefundResult> RefundPaymentAsync(
        string paymentId, decimal amount, CancellationToken cancellationToken = default)
    {
        var keyId = _configuration["Razorpay:KeyId"];
        var keySecret = _configuration["Razorpay:KeySecret"];

        if (string.IsNullOrEmpty(keyId) || string.IsNullOrEmpty(keySecret))
        {
            var mockRefundId = $"rfnd_mock_{Guid.NewGuid():N}";
            return new RazorpayRefundResult(mockRefundId, paymentId, amount, "processed");
        }

        var client = _httpClientFactory.CreateClient("Razorpay");
        var authToken = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{keyId}:{keySecret}"));
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authToken);

        var payload = new { amount = (int)(amount * 100) };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await client.PostAsync($"payments/{paymentId}/refund", content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(json);
        return new RazorpayRefundResult(
            doc.RootElement.GetProperty("id").GetString()!,
            paymentId, amount,
            doc.RootElement.GetProperty("status").GetString() ?? "processed");
    }
}
