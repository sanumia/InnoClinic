using Auth.Domain.Common;
using MediatR;

namespace Auth.Application.Auth.Commands.Logout;

public record LogoutCommand(string RefreshToken) : IRequest<Result>;