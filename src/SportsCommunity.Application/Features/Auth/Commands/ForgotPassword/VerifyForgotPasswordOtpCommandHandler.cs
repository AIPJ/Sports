using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Auth.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Auth.Commands.ForgotPassword;

public class VerifyForgotPasswordOtpCommandHandler : IRequestHandler<VerifyForgotPasswordOtpCommand, ForgotPasswordVerifyResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTime;

    public VerifyForgotPasswordOtpCommandHandler(IApplicationDbContext context, IDateTimeProvider dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async Task<ForgotPasswordVerifyResponse> Handle(VerifyForgotPasswordOtpCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive, cancellationToken)
            ?? throw new ForbiddenException("Invalid verification codes.");

        if (user.Role != UserRole.CommunityAdmin)
            throw new ForbiddenException("Invalid verification codes.");

        if (user.PasswordResetOtpExpiresAt < _dateTime.UtcNow
            || user.PasswordResetEmailOtp != request.EmailOtp
            || user.PasswordResetPhoneOtp != request.PhoneOtp)
            throw new ForbiddenException("Invalid or expired verification codes.");

        var resetToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
            .Replace("+", "").Replace("/", "").Replace("=", "");
        var tokenExpiresAt = _dateTime.UtcNow.AddMinutes(15);

        user.PasswordResetEmailOtp = null;
        user.PasswordResetPhoneOtp = null;
        user.PasswordResetOtpExpiresAt = null;
        user.PasswordResetToken = resetToken;
        user.PasswordResetTokenExpiresAt = tokenExpiresAt;

        _context.Update(user);
        await _context.SaveChangesAsync(cancellationToken);

        return new ForgotPasswordVerifyResponse(resetToken, tokenExpiresAt);
    }
}
