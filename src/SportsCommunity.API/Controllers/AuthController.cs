using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SportsCommunity.Application.Features.Auth.Commands.ForgotPassword;
using SportsCommunity.Application.Features.Auth.Commands.Login;
using SportsCommunity.Application.Features.Auth.Commands.Logout;
using SportsCommunity.Application.Features.Auth.Commands.RefreshToken;
using SportsCommunity.Application.Features.Auth.Commands.Register;
using SportsCommunity.Application.Features.Auth.Commands.SendOtp;
using SportsCommunity.Application.Features.Auth.Commands.VerifyOtp;
using System.Threading.RateLimiting;

namespace SportsCommunity.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        => Ok(await _mediator.Send(command));

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
        => Ok(await _mediator.Send(new LoginCommand(request.Email, request.Password, HttpContext.Connection.RemoteIpAddress?.ToString())));

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        => Ok(await _mediator.Send(new RefreshTokenCommand(request.RefreshToken, HttpContext.Connection.RemoteIpAddress?.ToString())));

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
    {
        await _mediator.Send(new LogoutCommand(request.RefreshToken, HttpContext.Connection.RemoteIpAddress?.ToString()));
        return NoContent();
    }

    [HttpPost("send-otp")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> SendOtp([FromBody] SendOtpCommand command)
        => Ok(await _mediator.Send(command));

    [HttpPost("verify-otp")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
        => Ok(await _mediator.Send(new VerifyOtpCommand(request.PhoneNumber, request.Otp, HttpContext.Connection.RemoteIpAddress?.ToString())));

    [HttpPost("forgot-password/send-otp")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> SendForgotPasswordOtp([FromBody] ForgotPasswordEmailRequest request)
        => Ok(await _mediator.Send(new SendForgotPasswordOtpCommand(request.Email)));

    [HttpPost("forgot-password/verify-otp")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> VerifyForgotPasswordOtp([FromBody] VerifyForgotPasswordOtpRequest request)
        => Ok(await _mediator.Send(new VerifyForgotPasswordOtpCommand(request.Email, request.EmailOtp, request.PhoneOtp)));

    [HttpPost("forgot-password/reset")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        => Ok(await _mediator.Send(new ResetPasswordCommand(request.Email, request.ResetToken, request.NewPassword)));
}

public record LoginRequest(string Email, string Password);
public record RefreshTokenRequest(string RefreshToken);
public record VerifyOtpRequest(string PhoneNumber, string Otp);
public record ForgotPasswordEmailRequest(string Email);
public record VerifyForgotPasswordOtpRequest(string Email, string EmailOtp, string PhoneOtp);
public record ResetPasswordRequest(string Email, string ResetToken, string NewPassword);
