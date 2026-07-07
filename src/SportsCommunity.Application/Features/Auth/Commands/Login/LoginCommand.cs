using MediatR;
using SportsCommunity.Application.Features.Auth.DTOs;

namespace SportsCommunity.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password, string? IpAddress = null) : IRequest<AuthResponse>;
