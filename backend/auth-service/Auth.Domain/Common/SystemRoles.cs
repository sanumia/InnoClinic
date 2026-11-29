namespace Auth.Domain.Common;

public static class SystemRoles
{
    public const string Admin = "Admin";
    public const string Patient = "Patient";

    public static bool IsSystem(string name) =>
        name.Equals(Admin, StringComparison.OrdinalIgnoreCase)
        || name.Equals(Patient, StringComparison.OrdinalIgnoreCase);
}
