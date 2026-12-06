using Auth.Domain.Common;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.Logout;

public record LogoutCommand(string RefreshToken) : IRequest<Result>;