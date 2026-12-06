using Auth.Domain.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.UseCases.Users.Commands;

public record ChangeUserRoleCommand(Guid UserId, Guid RoleId) : IRequest<Result>;
