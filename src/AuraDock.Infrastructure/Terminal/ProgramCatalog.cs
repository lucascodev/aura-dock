using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Infrastructure.Terminal;

public sealed class ProgramCatalog : ICommandCatalog
{
    private static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase) { ".exe", ".cmd", ".bat", ".com", ".ps1" };

    private readonly Task<IReadOnlySet<string>> programs = Task.Run(Find);

    // Reading every folder takes a moment, and until then nothing is known instead of making the window wait.
    public IReadOnlySet<string> GetPrograms() => programs.IsCompletedSuccessfully ? programs.Result : new HashSet<string>();

    private static IReadOnlySet<string> Find()
    {
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var folders = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var folder in folders.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                foreach (var file in Directory.EnumerateFiles(folder))
                {
                    if (!Extensions.Contains(Path.GetExtension(file))) continue;
                    found.Add(Path.GetFileName(file));
                    found.Add(Path.GetFileNameWithoutExtension(file));
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
            {
                // The PATH often keeps folders of programs that were removed.
            }
        }
        return found;
    }
}
