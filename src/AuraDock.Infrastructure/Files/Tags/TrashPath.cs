namespace AuraDock.Infrastructure.Files.Tags;

internal static class TrashPath
{
    private const string Folder = @"\$Recycle.Bin\";

    public static bool IsInTrash(string path) => path.Contains(Folder, StringComparison.OrdinalIgnoreCase);
}
