using FluentValidation;

namespace SportsCommunity.Application.Features.Auth.Commands.SendOtp;

public class SendOtpCommandValidator : AbstractValidator<SendOtpCommand>
{
    public SendOtpCommandValidator()
    {
        RuleFor(x => x.PhoneNumber).NotEmpty().MinimumLength(10).MaximumLength(20);
    }
}
