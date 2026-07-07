using MediatR;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;
using SportsCommunity.Application.Common.Interfaces;
using SportsCommunity.Application.Features.Auth.DTOs;

namespace SportsCommunity.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _dateTime;

    public RefreshTokenCommandHandler(
        IApplicationDbContext context,
        ITokenService tokenService,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _tokenService = tokenService;
        _dateTime = dateTime;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var existingToken = await _tokenService.GetRefreshTokenAsync(request.RefreshToken, cancellationToken)
            ?? throw new ForbiddenException("Invalid refresh token.");

        if (!existingToken.IsActive)
            throw new ForbiddenException("Refresh token is expired or revoked.");

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == existingToken.UserId && u.IsActive, cancellationToken)
            ?? throw new ForbiddenException("User not found.");

        existingToken.RevokedAt = _dateTime.UtcNow;
        existingToken.RevokedByIp = request.IpAddress;
        existingToken.ReasonRevoked = "Replaced by new token";

        var newRefreshToken = _tokenService.GenerateRefreshToken(user.Id, request.IpAddress);
        existingToken.ReplacedByToken = newRefreshToken.Token;

        _context.Update(existingToken);
        _context.Add(newRefreshToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            user.Id,
            user.Email,
            user.FullName,
            user.Role.ToString(),
            _tokenService.GenerateAccessToken(user),
            newRefreshToken.Token,
            _dateTime.UtcNow.AddMinutes(60));
    }
}
