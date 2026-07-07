using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SportsCommunity.Application.Common.Interfaces;

namespace SportsCommunity.Application.Features.Auth.Commands.SendOtp;

public class SendOtpCommandHandler : IRequestHandler<SendOtpCommand, OtpResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTime;
    private readonly IConfiguration _configuration;

    public SendOtpCommandHandler(
        IApplicationDbContext context,
        IDateTimeProvider dateTime,
        IConfiguration configuration)
    {
        _context = context;
        _dateTime = dateTime;
        _configuration = configuration;
    }

    public async Task<OtpResponse> Handle(SendOtpCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, cancellationToken);

        var otp = Random.Shared.Next(100000, 999999).ToString();
        var expiresAt = _dateTime.UtcNow.AddMinutes(5);

        if (user is null)
        {
            user = new Domain.Entities.User
            {
                PhoneNumber = request.PhoneNumber,
                Email = $"{request.PhoneNumber}@otp.local",
                PasswordHash = string.Empty,
                FirstName = "User",
                LastName = request.PhoneNumber[^4..],
                Role = Domain.Enums.UserRole.Member,
                CreatedAt = _dateTime.UtcNow
            };
            user.OtpCode = otp;
            user.OtpExpiresAt = expiresAt;
            _context.Add(user);
        }
        else
        {
            user.OtpCode = otp;
            user.OtpExpiresAt = expiresAt;
        }

        await _context.SaveChangesAsync(cancellationToken);

        var returnDevOtp = string.Equals(_configuration["Auth:ReturnDevOtpInResponse"], "true", StringComparison.OrdinalIgnoreCase);
        return new OtpResponse("OTP sent successfully.", expiresAt, returnDevOtp ? otp : null);
    }
}
