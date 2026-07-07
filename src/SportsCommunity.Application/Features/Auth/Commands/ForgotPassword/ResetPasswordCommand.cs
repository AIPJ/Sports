using MediatR;
using SportsCommunity.Application.Features.Auth.DTOs;

namespace SportsCommunity.Application.Features.Auth.Commands.ForgotPassword;

public record ResetPasswordCommand(
    string Email,
    string ResetToken,
    string NewPassword) : IRequest<ForgotPasswordResetResponse>;
