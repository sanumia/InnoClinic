using Auth.Application.DTOs;
using Auth.Domain.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.UseCases.Users.Commands;

public record UpdateUserCommand(Guid UserId, string Name, string Email) : IRequest<Result<UserResponse>>;

