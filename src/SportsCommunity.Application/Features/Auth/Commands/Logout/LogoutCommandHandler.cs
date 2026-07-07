using MediatR;
using SportsCommunity.Application.Common.Interfaces;

namespace SportsCommunity.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly ITokenService _tokenService;
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTime;

    public LogoutCommandHandler(
        ITokenService tokenService,
        IApplicationDbContext context,
        IDateTimeProvider dateTime)
    {
        _tokenService = tokenService;
        _context = context;
        _dateTime = dateTime;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await _tokenService.GetRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (token is { IsActive: true })
        {
            token.RevokedAt = _dateTime.UtcNow;
            token.RevokedByIp = request.IpAddress;
            token.ReasonRevoked = "Logout";
            _context.Update(token);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }
}
