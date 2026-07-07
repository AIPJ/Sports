using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SportsCommunity.Application.Common.Interfaces;

namespace SportsCommunity.Infrastructure.Payments;

public class CashfreeService : ICashfreeService
{
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<CashfreeService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    public CashfreeService(
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory,
        ILogger<CashfreeService> logger)
    {
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<CashfreeOrderResult> CreateOrderAsync(
        CashfreeCreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!HasCredentials())
        {
            var mockOrderId = $"order_mock_{Guid.NewGuid():N}";
            var mockSession = $"session_mock_{Guid.NewGuid():N}";
            _logger.LogWarning("Cashfree credentials not configured. Returning mock order {OrderId}", mockOrderId);
            return new CashfreeOrderResult(mockOrderId, mockSession, request.Amount, request.Currency);
        }

        var payload = new
        {
            order_amount = request.Amount,
            order_currency = request.Currency,
            customer_details = new
            {
                customer_id = request.CustomerId,
                customer_name = request.CustomerName,
                customer_email = request.CustomerEmail,
                customer_phone = NormalizePhone(request.CustomerPhone)
            },
            order_meta = new { return_url = request.ReturnUrl },
            order_note = request.OrderNote
        };

        var body = await SendAsync(HttpMethod.Post, "orders", payload, cancellationToken);
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        var orderId = root.GetProperty("order_id").GetString()!;
        var sessionId = root.GetProperty("payment_session_id").GetString()!;

        _logger.LogInformation("Cashfree order created {OrderId}", orderId);
        return new CashfreeOrderResult(orderId, sessionId, request.Amount, request.Currency);
    }

    public async Task<CashfreeOrderStatusResult> GetOrderStatusAsync(
        string orderId,
        CancellationToken cancellationToken = default)
    {
        if (!HasCredentials())
        {
            _logger.LogWarning("Cashfree credentials not configured. Treating mock order {OrderId} as PAID", orderId);
            return new CashfreeOrderStatusResult(orderId, "PAID", $"cf_pay_mock_{Guid.NewGuid():N}");
        }

        var body = await SendAsync(HttpMethod.Get, $"orders/{orderId}", null, cancellationToken);
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        var status = root.GetProperty("order_status").GetString() ?? "ACTIVE";
        string? paymentId = null;
        if (root.TryGetProperty("payments", out var payments)
            && payments.ValueKind == JsonValueKind.Array
            && payments.GetArrayLength() > 0)
        {
            paymentId = payments[0].GetProperty("cf_payment_id").GetString();
        }

        return new CashfreeOrderStatusResult(orderId, status, paymentId);
    }

    public async Task<CashfreeRefundResult> RefundPaymentAsync(
        string orderId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!HasCredentials())
            return new CashfreeRefundResult($"refund_mock_{Guid.NewGuid():N}", orderId, amount, "SUCCESS");

        var payload = new { refund_amount = amount, refund_id = $"refund_{Guid.NewGuid():N}" };
        var body = await SendAsync(HttpMethod.Post, $"orders/{orderId}/refunds", payload, cancellationToken);
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        return new CashfreeRefundResult(
            root.TryGetProperty("cf_refund_id", out var rid) ? rid.GetString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString(),
            orderId,
            amount,
            root.TryGetProperty("refund_status", out var rs) ? rs.GetString() ?? "SUCCESS" : "SUCCESS");
    }

    private bool HasCredentials()
    {
        var clientId = _configuration["Cashfree:ClientId"];
        var clientSecret = _configuration["Cashfree:ClientSecret"];
        return !string.IsNullOrWhiteSpace(clientId) && !string.IsNullOrWhiteSpace(clientSecret);
    }

    private async Task<string> SendAsync(
        HttpMethod method,
        string path,
        object? payload,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("Cashfree");
        using var request = new HttpRequestMessage(method, path);
        request.Headers.Add("x-client-id", _configuration["Cashfree:ClientId"]!);
        request.Headers.Add("x-client-secret", _configuration["Cashfree:ClientSecret"]!);
        request.Headers.Add("x-api-version", _configuration["Cashfree:ApiVersion"] ?? "2023-08-01");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (payload is not null)
        {
            request.Content = new StringContent(
                JsonSerializer.Serialize(payload, JsonOptions),
                Encoding.UTF8,
                "application/json");
        }

        var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Cashfree API {Method} {Path} failed: {Status} {Body}", method, path, response.StatusCode, body);
            throw new InvalidOperationException($"Cashfree API error: {body}");
        }

        return body;
    }

    private static string NormalizePhone(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length == 10) return digits;
        if (digits.Length > 10) return digits[^10..];
        return digits.PadLeft(10, '9');
    }
}
