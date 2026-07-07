using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Payments.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Payments.Commands.VerifyPayment;

public class VerifyPaymentCommandHandler : IRequestHandler<VerifyPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IRazorpayService _razorpay;
    private readonly IDateTimeProvider _dateTime;

    public VerifyPaymentCommandHandler(
        IApplicationDbContext context,
        IRazorpayService razorpay,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _razorpay = razorpay;
        _dateTime = dateTime;
    }

    public async Task<PaymentDto> Handle(VerifyPaymentCommand request, CancellationToken cancellationToken)
    {
        if (!_razorpay.VerifyPaymentSignature(
                request.RazorpayOrderId, request.RazorpayPaymentId, request.RazorpaySignature))
            throw new ForbiddenException("Invalid payment signature.");

        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.RazorpayOrderId == request.RazorpayOrderId, cancellationToken)
            ?? throw new NotFoundException("Payment", request.RazorpayOrderId);

        payment.RazorpayPaymentId = request.RazorpayPaymentId;
        payment.RazorpaySignature = request.RazorpaySignature;
        payment.TransactionId = request.RazorpayPaymentId;
        payment.Status = PaymentStatus.Paid;
        payment.UpdatedAt = _dateTime.UtcNow;

        var booking = await _context.Bookings.FirstAsync(b => b.Id == payment.BookingId, cancellationToken);
        booking.Status = BookingStatus.Confirmed;
        booking.UpdatedAt = _dateTime.UtcNow;

        _context.Update(payment);
        _context.Update(booking);
        await _context.SaveChangesAsync(cancellationToken);

        return new PaymentDto(
            payment.Id, payment.BookingId, payment.Amount, payment.Currency,
            payment.RazorpayOrderId, payment.RazorpayPaymentId, payment.Gateway.ToString(), payment.Status.ToString());
    }
}
