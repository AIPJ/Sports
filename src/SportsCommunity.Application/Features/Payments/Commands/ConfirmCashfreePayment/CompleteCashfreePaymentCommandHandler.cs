using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Payments.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Payments.Commands.ConfirmCashfreePayment;

public class CompleteCashfreePaymentCommandHandler : IRequestHandler<CompleteCashfreePaymentCommand, PaymentDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ICashfreeService _cashfree;
    private readonly IDateTimeProvider _dateTime;

    public CompleteCashfreePaymentCommandHandler(
        IApplicationDbContext context,
        ICashfreeService cashfree,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _cashfree = cashfree;
        _dateTime = dateTime;
    }

    public async Task<PaymentDto?> Handle(CompleteCashfreePaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments
            .Include(p => p.Booking)
            .FirstOrDefaultAsync(p => p.RazorpayOrderId == request.OrderId, cancellationToken);

        if (payment is null)
            return null;

        if (payment.Status == PaymentStatus.Paid)
            return ToDto(payment);

        var status = await _cashfree.GetOrderStatusAsync(request.OrderId, cancellationToken);
        if (!string.Equals(status.OrderStatus, "PAID", StringComparison.OrdinalIgnoreCase))
            return null;

        payment.Status = PaymentStatus.Paid;
        payment.TransactionId = status.PaymentId;
        payment.RazorpayPaymentId = status.PaymentId;
        payment.UpdatedAt = _dateTime.UtcNow;

        payment.Booking.Status = BookingStatus.Confirmed;
        payment.Booking.UpdatedAt = _dateTime.UtcNow;

        _context.Update(payment);
        _context.Update(payment.Booking);
        await _context.SaveChangesAsync(cancellationToken);

        return ToDto(payment);
    }

    internal static PaymentDto ToDto(Domain.Entities.Payment payment) =>
        new(
            payment.Id,
            payment.BookingId,
            payment.Amount,
            payment.Currency,
            payment.RazorpayOrderId,
            payment.TransactionId ?? payment.RazorpayPaymentId,
            payment.Gateway.ToString(),
            payment.Status.ToString());
}

public record CompleteCashfreePaymentCommand(string OrderId) : IRequest<PaymentDto?>;
