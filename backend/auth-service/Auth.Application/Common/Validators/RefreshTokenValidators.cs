using Auth.Application.UseCases.RefreshTokens.Commands;
using Auth.Application.UseCases.RefreshTokens.Queries;
using FluentValidation;

namespace Auth.Application.Common.Validators;

public class CreateRefreshTokenCommandValidator : AbstractValidator<CreateRefreshTokenCommand>
{
    public CreateRefreshTokenCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public class RevokeRefreshTokenCommandValidator : AbstractValidator<RevokeRefreshTokenCommand>
{
    public RevokeRefreshTokenCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class DeleteRefreshTokenCommandValidator : AbstractValidator<DeleteRefreshTokenCommand>
{
    public DeleteRefreshTokenCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class RevokeAllRefreshTokensCommandValidator : AbstractValidator<RevokeAllRefreshTokensCommand>
{
    public RevokeAllRefreshTokensCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public class GetRefreshTokenByIdQueryValidator : AbstractValidator<GetRefreshTokenByIdQuery>
{
    public GetRefreshTokenByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class GetRefreshTokensQueryValidator : AbstractValidator<GetRefreshTokensQuery>
{
    public GetRefreshTokensQueryValidator()
    {
        RuleFor(x => x.UserId)
            .Must(id => id is null || id != Guid.Empty);
    }
}

public class GetMyRefreshTokensQueryValidator : AbstractValidator<GetMyRefreshTokensQuery>;
