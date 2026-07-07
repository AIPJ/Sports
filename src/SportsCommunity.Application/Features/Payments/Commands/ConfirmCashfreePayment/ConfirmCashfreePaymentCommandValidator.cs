using FluentValidation;

namespace SportsCommunity.Application.Features.Payments.Commands.ConfirmCashfreePayment;

public class ConfirmCashfreePaymentCommandValidator : AbstractValidator<ConfirmCashfreePaymentCommand>
{
    public ConfirmCashfreePaymentCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().MaximumLength(100);
    }
}
