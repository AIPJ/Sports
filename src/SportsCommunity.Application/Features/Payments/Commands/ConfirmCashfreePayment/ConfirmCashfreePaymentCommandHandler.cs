using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Payments.DTOs;

namespace SportsCommunity.Application.Features.Payments.Commands.ConfirmCashfreePayment;

public class ConfirmCashfreePaymentCommandHandler : IRequestHandler<ConfirmCashfreePaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IMediator _mediator;

    public ConfirmCashfreePaymentCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IMediator mediator)
    {
        _context = context;
        _currentUser = currentUser;
        _mediator = mediator;
    }

    public async Task<PaymentDto> Handle(ConfirmCashfreePaymentCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException();

        var payment = await _context.Payments
            .Include(p => p.Booking)
            .FirstOrDefaultAsync(p => p.RazorpayOrderId == request.OrderId, cancellationToken);

        if (payment is not null && payment.Booking.UserId != userId)
            throw new ForbiddenException();

        var result = await _mediator.Send(new CompleteCashfreePaymentCommand(request.OrderId), cancellationToken);
        if (result is null)
            throw new ConflictException("Payment not completed or order not found.");

        return result;
    }
}
