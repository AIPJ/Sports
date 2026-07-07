using MediatR;
using SportsCommunity.Application.Features.Auth.DTOs;

namespace SportsCommunity.Application.Features.Auth.Commands.ForgotPassword;

public record VerifyForgotPasswordOtpCommand(
    string Email,
    string EmailOtp,
    string PhoneOtp) : IRequest<ForgotPasswordVerifyResponse>;
