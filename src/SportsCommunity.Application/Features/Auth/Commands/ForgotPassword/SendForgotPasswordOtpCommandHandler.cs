using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Auth.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Auth.Commands.ForgotPassword;

public class SendForgotPasswordOtpCommandHandler : IRequestHandler<SendForgotPasswordOtpCommand, ForgotPasswordOtpResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTime;
    private readonly IConfiguration _configuration;

    public SendForgotPasswordOtpCommandHandler(
        IApplicationDbContext context,
        IDateTimeProvider dateTime,
        IConfiguration configuration)
    {
        _context = context;
        _dateTime = dateTime;
        _configuration = configuration;
    }

    public async Task<ForgotPasswordOtpResponse> Handle(SendForgotPasswordOtpCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive, cancellationToken);

        if (user is null || user.Role != UserRole.CommunityAdmin)
            throw new ForbiddenException("No community admin account found for this email.");

        if (string.IsNullOrWhiteSpace(user.PhoneNumber))
            throw new ForbiddenException("This account has no phone number on file. Contact platform support.");

        var emailOtp = Random.Shared.Next(100000, 999999).ToString();
        var phoneOtp = Random.Shared.Next(100000, 999999).ToString();
        var expiresAt = _dateTime.UtcNow.AddMinutes(5);

        user.PasswordResetEmailOtp = emailOtp;
        user.PasswordResetPhoneOtp = phoneOtp;
        user.PasswordResetOtpExpiresAt = expiresAt;
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiresAt = null;

        _context.Update(user);
        await _context.SaveChangesAsync(cancellationToken);

        var returnDevOtp = string.Equals(_configuration["Auth:ReturnDevOtpInResponse"], "true", StringComparison.OrdinalIgnoreCase);
        var maskedPhone = MaskPhone(user.PhoneNumber);

        return new ForgotPasswordOtpResponse(
            "Verification codes sent to your email and mobile number.",
            maskedPhone,
            expiresAt,
            returnDevOtp ? emailOtp : null,
            returnDevOtp ? phoneOtp : null);
    }

    private static string MaskPhone(string phone)
    {
        if (phone.Length <= 4) return phone;
        return new string('*', phone.Length - 4) + phone[^4..];
    }
}
