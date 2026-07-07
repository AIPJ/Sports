using MediatR;

namespace SportsCommunity.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(string RefreshToken, string? IpAddress = null) : IRequest<Unit>;
