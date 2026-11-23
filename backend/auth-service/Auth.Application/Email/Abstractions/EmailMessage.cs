namespace Auth.Application.Email.Abstractions;

public record EmailMessage(string To, string Subject, string Body, bool IsHtml = true);

