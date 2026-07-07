using FluentValidation;

namespace SportsCommunity.Application.Features.Auth.Commands.ForgotPassword;

public class SendForgotPasswordOtpCommandValidator : AbstractValidator<SendForgotPasswordOtpCommand>
{
    public SendForgotPasswordOtpCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
    }
}
