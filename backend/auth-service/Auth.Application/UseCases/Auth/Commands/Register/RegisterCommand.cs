using Auth.Application.DTOs;
using Auth.Domain.Common;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.Register;

public record RegisterCommand(string Name, string Email, string Password) : IRequest<Result<AuthResponse>>;


