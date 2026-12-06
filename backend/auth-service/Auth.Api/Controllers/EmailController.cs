using Auth.Application.Email.Abstractions;
using Auth.Application.Security.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[ApiController]
[Route("api/dev/email")]
[AllowAnonymous]
public class EmailController : ControllerBase
{
    private readonly IEmailService _email;
    private readonly IWebHostEnvironment _env;

    public EmailController(IEmailService email, IWebHostEnvironment env)
    {
        _email = email;
        _env = env;
    }

    [HttpPost("test")]
    public async Task<IActionResult> Send([FromBody] SendTestEmailRequest request, CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var message = new EmailMessage(
            To: request.To,
            Subject: "Test email from Auth service",
            Body: "<p>If you can read this, email sending works.</p>");

        var result = await _email.SendAsync(message, ct);

        return result.IsSuccess
            ? Ok(new { message = "Email sent" })
            : Problem(statusCode: 500, title: result.Error.Code, detail: result.Error.Message);
    }
}

public record SendTestEmailRequest(string To);
