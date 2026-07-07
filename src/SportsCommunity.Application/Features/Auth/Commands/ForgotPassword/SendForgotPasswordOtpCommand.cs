using MediatR;
using SportsCommunity.Application.Features.Auth.DTOs;

namespace SportsCommunity.Application.Features.Auth.Commands.ForgotPassword;

public record SendForgotPasswordOtpCommand(string Email) : IRequest<ForgotPasswordOtpResponse>;
