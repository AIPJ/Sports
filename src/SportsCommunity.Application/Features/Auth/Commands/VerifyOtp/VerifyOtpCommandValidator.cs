using FluentValidation;

namespace SportsCommunity.Application.Features.Auth.Commands.VerifyOtp;

public class VerifyOtpCommandValidator : AbstractValidator<VerifyOtpCommand>
{
    public VerifyOtpCommandValidator()
    {
        RuleFor(x => x.PhoneNumber).NotEmpty().MinimumLength(10);
        RuleFor(x => x.Otp).NotEmpty().Length(6);
    }
}
