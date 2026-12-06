using Auth.Application.UseCases.Permissions;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;

namespace Auth.Application.UseCases.Roles.Commands;

internal static class PermissionLoader
{
    public static async Task<Result<List<Permission>>> LoadAsync(
        IPermissionRepository permissions,
        IReadOnlyList<Guid> ids,
        CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        var loaded = (await permissions.GetByIdsAsync(distinct, ct)).ToList();
        if (loaded.Count != distinct.Count)
            return Result<List<Permission>>.Failure(PermissionErrors.NotFound);

        return Result<List<Permission>>.Success(loaded);
    }
}
