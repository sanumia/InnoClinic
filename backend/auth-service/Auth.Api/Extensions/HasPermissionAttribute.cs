using Microsoft.AspNetCore.Authorization;

namespace Auth.Api.Extensions;

public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission)
    {
        Policy = permission;
    }
}
