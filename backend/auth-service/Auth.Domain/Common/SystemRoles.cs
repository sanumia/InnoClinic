namespace Auth.Domain.Common;

public static class SystemRoles
{
    public const string Admin = "Admin";
    public const string Patient = "Patient";
    public const string Doctor = "Doctor";
    public const string Receptionist = "Receptionist";
    public static bool IsSystem(string name) =>
        name.Equals(Admin, StringComparison.OrdinalIgnoreCase)
        || name.Equals(Patient, StringComparison.OrdinalIgnoreCase);
}
