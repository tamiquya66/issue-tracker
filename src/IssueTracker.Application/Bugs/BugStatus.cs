using System.Text.Json;

namespace IssueTracker.Application.Bugs;

public enum BugStatus
{
    New,
    UnderReview,
    NeedsInfo,
    Planned,
    InProgress,
    Fixed,
    Closed,
    Rejected
}

internal static class BugStatusNames
{
    private static readonly Dictionary<string, BugStatus> ByName = Enum.GetValues<BugStatus>()
        .ToDictionary(Format, StringComparer.OrdinalIgnoreCase);

    internal static string Format(BugStatus status) =>
        JsonNamingPolicy.SnakeCaseUpper.ConvertName(status.ToString());

    internal static bool TryParse(string value, out BugStatus status) =>
        ByName.TryGetValue(value.Trim(), out status);

    internal static bool IsResolved(this BugStatus status) =>
        status is BugStatus.Closed or BugStatus.Rejected;
}