namespace AuraDock.Infrastructure.Tests.Common;

// Each test works in a folder of its own, which goes away at the end.
internal sealed class TemporaryFolder : IDisposable
{
    public TemporaryFolder() => Directory.CreateDirectory(Root);

    public string Root { get; } = Path.Combine(Path.GetTempPath(), "AuraDock.Tests", Path.GetRandomFileName());

    public string GetPath(string name) => Path.Combine(Root, name.Replace('/', Path.DirectorySeparatorChar));

    public string CreateFolder(string name) => Directory.CreateDirectory(GetPath(name)).FullName;

    public string CreateFile(string name, string content = "x")
    {
        var path = GetPath(name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        return path;
    }

    // Windows only allows links to who has the developer mode or is an administrator.
    public bool TryCreateLink(string name, string target)
    {
        try
        {
            Directory.CreateSymbolicLink(GetPath(name), target);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public void Dispose() => Directory.Delete(Root, true);
}
