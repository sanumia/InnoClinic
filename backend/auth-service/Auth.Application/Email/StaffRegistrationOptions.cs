namespace Auth.Application.Email;

public class StaffRegistrationOptions
{
    public const string SectionName = "StaffRegistration";
    public List<string> AllowedDomains { get; set; } = [];
}
