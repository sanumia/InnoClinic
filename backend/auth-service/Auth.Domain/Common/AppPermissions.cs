namespace Auth.Domain.Common;

public static class AppPermissions
{
    public const string UsersRead = "users:read";
    public const string UsersWrite = "users:write";
    public const string RolesRead = "roles:read";
    public const string RolesWrite = "roles:write";
    public const string PermissionsRead = "permissions:read";
    public const string PermissionsWrite = "permissions:write";
    public const string TokensRead = "tokens:read";
    public const string TokensWrite = "tokens:write";

    public static readonly IReadOnlyList<string> All =
    [
        UsersRead,
        UsersWrite,
        RolesRead,
        RolesWrite,
        PermissionsRead,
        PermissionsWrite,
        TokensRead,
        TokensWrite
    ];
}
