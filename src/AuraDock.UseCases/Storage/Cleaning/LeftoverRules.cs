namespace AuraDock.UseCases.Storage.Cleaning;

// A folder only counts when the file that can create it again is next to it.
public static class LeftoverRules
{
    private static readonly string[] Node = ["package.json"];
    private static readonly string[] DotNet = [".csproj", ".fsproj", ".vbproj"];

    private static readonly Dictionary<string, string[]> Folders = new(StringComparer.OrdinalIgnoreCase)
    {
        ["node_modules"] = Node,
        [".next"] = Node,
        [".nuxt"] = Node,
        [".turbo"] = Node,
        [".angular"] = Node,
        [".parcel-cache"] = Node,
        ["bin"] = DotNet,
        ["obj"] = DotNet,
        ["target"] = ["Cargo.toml"],
        [".venv"] = ["pyproject.toml", "requirements.txt", "setup.py"],
        ["venv"] = ["pyproject.toml", "requirements.txt", "setup.py"],
        [".gradle"] = ["build.gradle", "build.gradle.kts"],
        ["Library"] = ["ProjectSettings"],
        [".godot"] = ["project.godot"]
    };

    public static bool IsLeftover(string folder, IReadOnlyCollection<string> neighbors) =>
        Folders.TryGetValue(folder, out var sources) && sources.Any(source => neighbors.Any(neighbor => Matches(neighbor, source)));

    private static bool Matches(string neighbor, string source) =>
        DotNet.Contains(source) ? neighbor.EndsWith(source, StringComparison.OrdinalIgnoreCase) : neighbor.Equals(source, StringComparison.OrdinalIgnoreCase);
}
