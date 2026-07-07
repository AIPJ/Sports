using FluentValidation;

namespace SportsCommunity.Application.Features.Auth.Commands.ForgotPassword;

public class VerifyForgotPasswordOtpCommandValidator : AbstractValidator<VerifyForgotPasswordOtpCommand>
{
    public VerifyForgotPasswordOtpCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.EmailOtp).NotEmpty().Length(6);
        RuleFor(x => x.PhoneOtp).NotEmpty().Length(6);
    }
}
