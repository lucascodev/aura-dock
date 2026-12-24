namespace AuraDock.Infrastructure.Files.Transfer;

// Windows marks what came from the internet to warn before running it. Extracting has to pass the mark on, or the warning is lost.
internal static class DownloadMark
{
    private const string Stream = ":Zone.Identifier";

    public static string? Read(string file)
    {
        try
        {
            return File.ReadAllText(file + Stream);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return null;
        }
    }

    public static void Write(string folder, string mark)
    {
        foreach (var file in Directory.EnumerateFiles(folder, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint })) TryWrite(file, mark);
    }

    // Disks without this feature, such as some USB drives, refuse the mark.
    private static void TryWrite(string file, string mark)
    {
        try
        {
            File.WriteAllText(file + Stream, mark);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException)
        {
        }
    }
}
