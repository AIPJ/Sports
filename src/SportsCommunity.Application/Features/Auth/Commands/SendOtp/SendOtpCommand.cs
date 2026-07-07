using MediatR;

namespace SportsCommunity.Application.Features.Auth.Commands.SendOtp;

public record SendOtpCommand(string PhoneNumber) : IRequest<OtpResponse>;

public record OtpResponse(string Message, DateTime ExpiresAt, string? DevOtp = null);
