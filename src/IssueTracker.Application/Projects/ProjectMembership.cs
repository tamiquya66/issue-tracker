namespace IssueTracker.Application.Projects;

public sealed record ProjectMembership(
    ProjectData Project,
    IReadOnlyList<string> Roles)
{
    public const string ManagerRole = "MANAGER";

    public bool CanManage => Roles.Contains(ManagerRole, StringComparer.OrdinalIgnoreCase);
}
