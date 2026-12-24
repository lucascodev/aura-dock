namespace AuraDock.Infrastructure.Tests.Languages;

internal static class SourceFolder
{
    private const string Mark = "Directory.Build.props";
    private static readonly string[] Generated = ["bin", "obj"];

    public static string Root { get; } = Path.Combine(FindRepository(), "src");

    public static IEnumerable<string> GetFiles(string extension) =>
        Directory.EnumerateFiles(Root, $"*{extension}", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(Root, path).Split(Path.DirectorySeparatorChar).Any(Generated.Contains));

    private static string FindRepository()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, Mark))) folder = folder.Parent;
        return folder?.FullName ?? throw new InvalidOperationException("The tests run from inside the repository.");
    }
}
