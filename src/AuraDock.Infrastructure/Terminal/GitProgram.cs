using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using AuraDock.Infrastructure.Common.Processes;

namespace AuraDock.Infrastructure.Terminal;

internal static class GitProgram
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(4);
    private static readonly Lazy<string?> Installed = new(Find);

    // Null when git is missing or took too long.
    public static async Task<(int Code, string Output)?> RunAsync(string folder, string distribution, params string[] arguments)
    {
        if (CreateStart(folder, distribution) is not { } start) return null;
        foreach (var argument in arguments) start.ArgumentList.Add(argument);
        start.RedirectStandardOutput = true;
        start.RedirectStandardError = true;
        start.StandardOutputEncoding = Encoding.UTF8;
        start.CreateNoWindow = true;
        try
        {
            using var process = Process.Start(start);
            return process is null ? null : await ReadAsync(process);
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException or IOException)
        {
            return null;
        }
    }

    private static async Task<(int Code, string Output)?> ReadAsync(Process process)
    {
        using var limit = new CancellationTokenSource(Limit);
        try
        {
            var errors = process.StandardError.ReadToEndAsync(limit.Token);
            var output = await process.StandardOutput.ReadToEndAsync(limit.Token);
            await errors;
            await process.WaitForExitAsync(limit.Token);
            return (process.ExitCode, output);
        }
        catch (OperationCanceledException)
        {
            process.Kill();
            return null;
        }
    }

    private static ProcessStartInfo? CreateStart(string folder, string distribution)
    {
        if (distribution.Length > 0) return new ProcessStartInfo(SystemProgram.GetPath("wsl.exe")) { ArgumentList = { "-d", distribution, "--cd", folder, "--exec", "git" } };
        return Installed.Value is { } program ? new ProcessStartInfo(program) { WorkingDirectory = folder } : null;
    }

    // By name alone, Windows would also look in the current folder.
    private static string? Find() => (Environment.GetEnvironmentVariable("PATH") ?? "")
        .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Where(Path.IsPathFullyQualified)
        .Select(folder => Path.Combine(folder, "git.exe"))
        .FirstOrDefault(File.Exists);
}
