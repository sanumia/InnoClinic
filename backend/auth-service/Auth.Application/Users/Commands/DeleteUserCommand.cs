using Auth.Domain.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.Users.Commands;

public record DeleteUserCommand(Guid UserId) : IRequest<Result>;
