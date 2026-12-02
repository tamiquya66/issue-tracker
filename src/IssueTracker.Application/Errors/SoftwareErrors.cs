namespace IssueTracker.Application.Errors;

public static class SoftwareErrors
{
    public const string NotFound = "Software.NotFound";
    public const string VersionNotFound = "SoftwareVersion.NotFound";
    public const string AlreadyReleased = "SoftwareVersion.AlreadyReleased";
    public const string Forbidden = "Software.Forbidden";
}