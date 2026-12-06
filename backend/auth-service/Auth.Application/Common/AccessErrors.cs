using Auth.Domain.Common;

namespace Auth.Application.Common;

public static class AccessErrors
{
    public static readonly Error Forbidden =
        new("Access.Forbidden", "You do not have permission to perform this action.");
}
