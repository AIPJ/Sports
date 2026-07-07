using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Auth.DTOs;
using SportsCommunity.Domain.Enums;

namespace SportsCommunity.Application.Features.Auth.Commands.ForgotPassword;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ForgotPasswordResetResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _dateTime;

    public ResetPasswordCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _dateTime = dateTime;
    }

    public async Task<ForgotPasswordResetResponse> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive, cancellationToken)
            ?? throw new ForbiddenException("Unable to reset password.");

        if (user.Role != UserRole.CommunityAdmin)
            throw new ForbiddenException("Unable to reset password.");

        if (user.PasswordResetToken != request.ResetToken
            || user.PasswordResetTokenExpiresAt < _dateTime.UtcNow)
            throw new ForbiddenException("Reset session expired. Please start again.");

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiresAt = null;

        foreach (var token in user.RefreshTokens.Where(t => t.RevokedAt == null))
            token.RevokedAt = _dateTime.UtcNow;

        _context.Update(user);
        await _context.SaveChangesAsync(cancellationToken);

        return new ForgotPasswordResetResponse("Password updated successfully. You can sign in with your new password.");
    }
}
