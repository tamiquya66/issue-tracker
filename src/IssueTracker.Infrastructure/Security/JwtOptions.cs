namespace IssueTracker.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string SigningKey { get; set; } = string.Empty;

    public int LifetimeMinutes { get; set; } = 1;
}