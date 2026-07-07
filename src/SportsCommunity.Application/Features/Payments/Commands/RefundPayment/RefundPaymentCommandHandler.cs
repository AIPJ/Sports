using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Payments.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Payments.Commands.RefundPayment;

public class RefundPaymentCommandHandler : IRequestHandler<RefundPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IRazorpayService _razorpay;
    private readonly ICashfreeService _cashfree;
    private readonly IDateTimeProvider _dateTime;

    public RefundPaymentCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IRazorpayService razorpay,
        ICashfreeService cashfree,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _currentUser = currentUser;
        _razorpay = razorpay;
        _cashfree = cashfree;
        _dateTime = dateTime;
    }

    public async Task<PaymentDto> Handle(RefundPaymentCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.Role is not ("CommunityAdmin" or "SuperAdmin"))
            throw new ForbiddenException();

        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken)
            ?? throw new NotFoundException("Payment", request.PaymentId);

        if (payment.Status != PaymentStatus.Paid)
            throw new ConflictException("Only paid payments can be refunded.");

        var refundAmount = request.Amount ?? payment.Amount;

        if (payment.Gateway == PaymentGateway.Cashfree)
        {
            if (string.IsNullOrEmpty(payment.RazorpayOrderId))
                throw new ConflictException("Payment has no Cashfree order ID.");
            await _cashfree.RefundPaymentAsync(payment.RazorpayOrderId, refundAmount, cancellationToken);
        }
        else
        {
            if (string.IsNullOrEmpty(payment.RazorpayPaymentId))
                throw new ConflictException("Payment has no Razorpay payment ID.");
            await _razorpay.RefundPaymentAsync(payment.RazorpayPaymentId, refundAmount, cancellationToken);
        }

        payment.Status = PaymentStatus.Refunded;
        payment.UpdatedAt = _dateTime.UtcNow;
        payment.UpdatedBy = _currentUser.UserId;

        var booking = await _context.Bookings.FirstAsync(b => b.Id == payment.BookingId, cancellationToken);
        booking.Status = BookingStatus.Cancelled;

        _context.Update(payment);
        _context.Update(booking);
        await _context.SaveChangesAsync(cancellationToken);

        return new PaymentDto(
            payment.Id, payment.BookingId, payment.Amount, payment.Currency,
            payment.RazorpayOrderId, payment.TransactionId ?? payment.RazorpayPaymentId,
            payment.Gateway.ToString(), payment.Status.ToString());
    }
}
