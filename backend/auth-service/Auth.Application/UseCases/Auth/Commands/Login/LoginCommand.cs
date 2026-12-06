using Auth.Application.DTOs;
using Auth.Domain.Common;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<Result<AuthResponse>>;

