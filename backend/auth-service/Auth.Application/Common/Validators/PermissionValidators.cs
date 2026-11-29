using Auth.Application.UseCases.Permissions.Commands;
using Auth.Application.UseCases.Permissions.Queries;
using FluentValidation;

namespace Auth.Application.Common.Validators;

public class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
{
    public CreatePermissionCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100)
            .Matches("^[a-z][a-z0-9]*:[a-z][a-z0-9]*$")
            .WithMessage("Permission name must look like 'users:read'.");
    }
}

public class UpdatePermissionCommandValidator : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionCommandValidator()
    {
        RuleFor(x => x.PermissionId).NotEmpty();
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100)
            .Matches("^[a-z][a-z0-9]*:[a-z][a-z0-9]*$")
            .WithMessage("Permission name must look like 'users:read'.");
    }
}

public class DeletePermissionCommandValidator : AbstractValidator<DeletePermissionCommand>
{
    public DeletePermissionCommandValidator()
    {
        RuleFor(x => x.PermissionId).NotEmpty();
    }
}

public class GetPermissionByIdQueryValidator : AbstractValidator<GetPermissionByIdQuery>
{
    public GetPermissionByIdQueryValidator()
    {
        RuleFor(x => x.PermissionId).NotEmpty();
    }
}

public class GetAllPermissionsQueryValidator : AbstractValidator<GetAllPermissionsQuery>;
