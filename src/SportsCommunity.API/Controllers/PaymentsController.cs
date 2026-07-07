using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SportsCommunity.Application.Features.Payments.Commands.ConfirmCashfreePayment;
using SportsCommunity.Application.Features.Payments.Commands.CreateOrder;
using SportsCommunity.Application.Features.Payments.Commands.RefundPayment;
using SportsCommunity.Application.Features.Payments.Commands.VerifyPayment;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator) => _mediator = mediator;

    [HttpPost("create-order")]
    [Authorize]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        => Ok(await _mediator.Send(new CreateOrderCommand(request.BookingId)));

    [HttpPost("verify")]
    [Authorize]
    public async Task<IActionResult> Verify([FromBody] VerifyPaymentCommand command)
        => Ok(await _mediator.Send(command));

    [HttpPost("confirm-cashfree")]
    [Authorize]
    public async Task<IActionResult> ConfirmCashfree([FromBody] ConfirmCashfreePaymentRequest request)
        => Ok(await _mediator.Send(new ConfirmCashfreePaymentCommand(request.OrderId)));

    [HttpPost("refund")]
    [Authorize(Policy = "CommunityAdmin")]
    public async Task<IActionResult> Refund([FromBody] RefundPaymentRequest request)
        => Ok(await _mediator.Send(new RefundPaymentCommand(request.PaymentId, request.Amount)));

    [HttpPost("webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> Webhook([FromBody] RazorpayWebhookPayload payload)
    {
        if (payload.Event == "payment.captured" && payload.Payload?.Payment?.Entity is not null)
        {
            var entity = payload.Payload.Payment.Entity;
            await _mediator.Send(new VerifyPaymentCommand(
                entity.OrderId, entity.Id, entity.Signature ?? string.Empty));
        }

        return Ok();
    }

    [HttpPost("cashfree/webhook")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> CashfreeWebhook([FromBody] CashfreeWebhookPayload payload)
    {
        if (string.Equals(payload.Data?.Order?.OrderStatus, "PAID", StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrEmpty(payload.Data?.Order?.OrderId))
        {
            await _mediator.Send(new CompleteCashfreePaymentCommand(payload.Data.Order.OrderId));
        }

        return Ok();
    }
}

public record CreateOrderRequest(Guid BookingId);
public record RefundPaymentRequest(Guid PaymentId, decimal? Amount = null);
public record ConfirmCashfreePaymentRequest(string OrderId);

public record RazorpayWebhookPayload(string Event, RazorpayWebhookPayloadData? Payload);
public record RazorpayWebhookPayloadData(RazorpayPaymentWrapper? Payment);
public record RazorpayPaymentWrapper(RazorpayPaymentEntity? Entity);
public record RazorpayPaymentEntity(string Id, string OrderId, string? Signature);

public record CashfreeWebhookPayload(string Type, CashfreeWebhookData? Data);
public record CashfreeWebhookData(CashfreeWebhookOrder? Order);
public record CashfreeWebhookOrder(string? OrderId, string? OrderStatus);
