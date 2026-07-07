using MediatR;
using SportsCommunity.Application.Features.Auth.DTOs;

namespace SportsCommunity.Application.Features.Auth.Commands.VerifyOtp;

public record VerifyOtpCommand(string PhoneNumber, string Otp, string? IpAddress = null) : IRequest<AuthResponse>;
