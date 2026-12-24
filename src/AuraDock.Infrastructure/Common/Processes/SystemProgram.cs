using System.Diagnostics;

namespace AuraDock.Infrastructure.Common.Processes;

// The programs that come with Windows, always from its own folder and never from one with the same name somewhere else.
internal static class SystemProgram
{
    public static string GetPath(string name) => Path.Combine(Environment.SystemDirectory, name);

    // The only one that lives outside the system folder.
    public static string Explorer { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");

    public static void Open(string name, string arguments = "") => Process.Start(new ProcessStartInfo(GetPath(name), arguments) { UseShellExecute = true })?.Dispose();

    // Null when the program did not even start.
    public static async Task<int?> RunAsync(string path, params string[] arguments)
    {
        var start = new ProcessStartInfo(path) { UseShellExecute = false, CreateNoWindow = true };
        foreach (var argument in arguments) start.ArgumentList.Add(argument);
        using var process = Process.Start(start);
        if (process is null) return null;
        await process.WaitForExitAsync();
        return process.ExitCode;
    }
}
