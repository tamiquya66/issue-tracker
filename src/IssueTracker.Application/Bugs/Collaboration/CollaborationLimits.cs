namespace IssueTracker.Application.Collaboration;

internal static class CollaborationLimits
{
    public const int MaxCommentLength = 4000;
    public const int MaxFileNameLength = 255;
    public const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private static readonly Dictionary<string, string> MediaTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".png"] = "image/png",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".gif"] = "image/gif",
            [".webp"] = "image/webp",
            [".pdf"] = "application/pdf",
            [".txt"] = "text/plain",
            [".log"] = "text/plain",
            [".json"] = "application/json",
            [".csv"] = "text/csv",
            [".zip"] = "application/zip"
        };

    public static string AllowedExtensions => string.Join(", ", MediaTypes.Keys);

    public static bool TryGetMediaType(string fileName, out string mediaType)
    {
        if (MediaTypes.TryGetValue(Path.GetExtension(fileName), out var found))
        {
            mediaType = found;
            return true;
        }

        mediaType = string.Empty;
        return false;
    }
}