using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Payments.DTOs;
using SportsCommunity.Domain.Entities;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Payments.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly ICashfreeService _cashfree;
    private readonly IRazorpayService _razorpay;
    private readonly IDateTimeProvider _dateTime;
    private readonly IConfiguration _configuration;

    public CreateOrderCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        ICashfreeService cashfree,
        IRazorpayService razorpay,
        IDateTimeProvider dateTime,
        IConfiguration configuration)
    {
        _context = context;
        _currentUser = currentUser;
        _cashfree = cashfree;
        _razorpay = razorpay;
        _dateTime = dateTime;
        _configuration = configuration;
    }

    public async Task<CreateOrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();
        var provider = _configuration["Payments:Provider"] ?? "Cashfree";

        var user = await _context.Users.FirstAsync(u => u.Id == userId, cancellationToken);

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == request.BookingId && b.UserId == userId, cancellationToken)
            ?? throw new NotFoundException(nameof(Booking), request.BookingId);

        if (booking.Status == BookingStatus.Cancelled)
            throw new ConflictException("Cannot pay for a cancelled booking.");

        decimal baseAmount;
        if (booking.GameId.HasValue)
        {
            var game = await _context.Games.FirstAsync(g => g.Id == booking.GameId, cancellationToken);
            baseAmount = game.PricePerPlayer;
        }
        else if (booking.EventBatchId.HasValue)
        {
            baseAmount = booking.Amount > 0
                ? booking.Amount
                : (await _context.EventBatches.FirstAsync(b => b.Id == booking.EventBatchId, cancellationToken)).PricePerPlayer;
        }
        else
            throw new ConflictException("Booking is not linked to a game or batch.");

        var amount = Math.Round(baseAmount * 1.04m, 2);

        if (string.Equals(provider, "Razorpay", StringComparison.OrdinalIgnoreCase))
            return await CreateRazorpayOrderAsync(booking, userId, amount, cancellationToken);

        return await CreateCashfreeOrderAsync(booking, user, userId, amount, cancellationToken);
    }

    private async Task<CreateOrderResponse> CreateCashfreeOrderAsync(
        Booking booking, User user, Guid userId, decimal amount, CancellationToken cancellationToken)
    {
        var frontendUrl = _configuration["Cashfree:ReturnUrlBase"] ?? "http://localhost:3000";
        var returnUrl = $"{frontendUrl.TrimEnd('/')}/payment/return?order_id={{order_id}}";

        var phone = string.IsNullOrWhiteSpace(user.PhoneNumber) ? "9999999999" : user.PhoneNumber;
        var order = await _cashfree.CreateOrderAsync(new CashfreeCreateOrderRequest(
            amount,
            "INR",
            user.Id.ToString(),
            user.FullName,
            user.Email,
            phone,
            returnUrl,
            $"Booking {booking.Id}"), cancellationToken);

        var payment = new Payment
        {
            BookingId = booking.Id,
            Amount = amount,
            Currency = "INR",
            Gateway = PaymentGateway.Cashfree,
            RazorpayOrderId = order.OrderId,
            PaymentSessionId = order.PaymentSessionId,
            Status = PaymentStatus.Pending,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Add(payment);
        await _context.SaveChangesAsync(cancellationToken);

        var mode = _configuration["Cashfree:Environment"] ?? "sandbox";
        var clientId = _configuration["Cashfree:ClientId"] ?? string.Empty;

        return new CreateOrderResponse(
            payment.Id,
            "Cashfree",
            order.OrderId,
            order.PaymentSessionId,
            amount,
            "INR",
            clientId,
            mode);
    }

    private async Task<CreateOrderResponse> CreateRazorpayOrderAsync(
        Booking booking, Guid userId, decimal amount, CancellationToken cancellationToken)
    {
        var order = await _razorpay.CreateOrderAsync(amount, "INR", booking.Id.ToString(), cancellationToken);

        var payment = new Payment
        {
            BookingId = booking.Id,
            Amount = amount,
            Currency = "INR",
            Gateway = PaymentGateway.Razorpay,
            RazorpayOrderId = order.OrderId,
            Status = PaymentStatus.Pending,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Add(payment);
        await _context.SaveChangesAsync(cancellationToken);

        var keyId = _configuration["Razorpay:KeyId"] ?? string.Empty;

        return new CreateOrderResponse(
            payment.Id,
            "Razorpay",
            order.OrderId,
            null,
            amount,
            "INR",
            keyId,
            "production");
    }
}
