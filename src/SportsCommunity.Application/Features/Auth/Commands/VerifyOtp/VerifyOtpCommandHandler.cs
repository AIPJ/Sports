using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Auth.DTOs;

namespace SportsCommunity.Application.Features.Auth.Commands.VerifyOtp;

public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _dateTime;

    public VerifyOtpCommandHandler(
        IApplicationDbContext context,
        ITokenService tokenService,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _tokenService = tokenService;
        _dateTime = dateTime;
    }

    public async Task<AuthResponse> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, cancellationToken)
            ?? throw new ForbiddenException("Invalid phone number or OTP.");

        if (user.OtpCode != request.Otp || user.OtpExpiresAt < _dateTime.UtcNow)
            throw new ForbiddenException("Invalid or expired OTP.");

        user.IsPhoneVerified = true;
        user.OtpCode = null;
        user.OtpExpiresAt = null;

        var refreshToken = _tokenService.GenerateRefreshToken(user.Id, request.IpAddress);
        _context.Add(refreshToken);

        if (user.Role == Domain.Enums.UserRole.Member)
        {
            var hasProfile = await _context.MemberProfiles.AnyAsync(p => p.UserId == user.Id, cancellationToken);
            if (!hasProfile)
            {
                _context.Add(new Domain.Entities.MemberProfile
                {
                    UserId = user.Id,
                    DisplayName = user.FullName,
                    CreatedAt = _dateTime.UtcNow,
                    CreatedBy = user.Id
                });
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            user.Id,
            user.Email,
            user.FullName,
            user.Role.ToString(),
            _tokenService.GenerateAccessToken(user),
            refreshToken.Token,
            _dateTime.UtcNow.AddMinutes(60));
    }
}
