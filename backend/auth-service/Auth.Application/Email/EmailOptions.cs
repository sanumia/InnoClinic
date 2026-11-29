namespace Auth.Application.Email;

public class EmailOptions
{
    public const string SectionName = "Email";

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1025;
    public string? User { get; set; }
    public string? Password { get; set; }
    public string FromAddress { get; set; } = "noreply@innoclinic.local";
    public string FromName { get; set; } = "InnoClinic";

    public string Security { get; set; } = "Auto";

    public int TimeoutMs { get; set; } = 15000;
}
