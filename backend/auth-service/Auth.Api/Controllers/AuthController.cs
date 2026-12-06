using Auth.Api.Extensions;
using Auth.Application.Common.Interfaces;
using Auth.Application.UseCases.Auth.Commands.ChangePassword;
using Auth.Application.UseCases.Auth.Commands.ConfirmEmail;
using Auth.Application.UseCases.Auth.Commands.ForgotPassword;
using Auth.Application.UseCases.Auth.Commands.Login;
using Auth.Application.UseCases.Auth.Commands.Logout;
using Auth.Application.UseCases.Auth.Commands.Refresh;
using Auth.Application.UseCases.Auth.Commands.Register;
using Auth.Application.UseCases.Auth.Commands.ResendConfirmation;
using Auth.Application.UseCases.Auth.Commands.ResetPassword;
using Auth.Application.UseCases.Auth.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUser _current;

    public AuthController(IMediator mediator, ICurrentUser current)
    {
        _mediator = mediator;
        _current = current;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpGet("confirm-email")]
    [AllowAnonymous]
    public Task<IActionResult> ConfirmEmailFromLink([FromQuery] string email, [FromQuery] string token, CancellationToken ct) =>
        ConfirmEmail(new ConfirmEmailCommand(email, token), ct);

    [HttpPost("confirm-email")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPost("resend-confirmation")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendConfirmation(
        [FromBody] ResendConfirmationEmailCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout([FromBody] LogoutCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        if (_current.UserId is null)
            return Unauthorized();

        var result = await _mediator.Send(
            new ChangePasswordCommand(_current.UserId.Value, request.CurrentPassword, request.NewPassword),
            ct);

        return result.ToActionResult();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCurrentUserQuery(), ct);
        return result.ToActionResult();
    }
}

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
