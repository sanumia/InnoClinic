using Auth.Domain.Common;
using MediatR;

namespace Auth.Application.UseCases.Admin.Commands;

public record AddStaffToWhitelistCommand(string Email, string RoleName) : IRequest<Result<Guid>>
{
}
