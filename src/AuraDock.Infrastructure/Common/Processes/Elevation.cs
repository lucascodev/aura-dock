using System.Diagnostics;
using System.Text;

namespace AuraDock.Infrastructure.Common.Processes;

// Windows shows its own request before running any of these.
internal static class Elevation
{
    public static async Task RunAsync(string program, string arguments, string problem)
    {
        var start = new ProcessStartInfo(SystemProgram.GetPath(program), arguments) { UseShellExecute = true, Verb = "runas", WindowStyle = ProcessWindowStyle.Hidden };
        using var process = Process.Start(start) ?? throw new InvalidOperationException(problem);
        await process.WaitForExitAsync();
        if (process.ExitCode != 0) throw new InvalidOperationException(problem);
    }

    // The script goes encoded, so that no character of it changes the command.
    // PowerShell looks for commands first in a folder that any program of the person can write to, and only the one of Windows is safe for an administrator.
    public static Task RunScriptAsync(string script, string problem)
    {
        var modules = SystemProgram.GetPath(@"WindowsPowerShell\v1.0\Modules");
        var guarded = $"$env:PSModulePath = '{modules}'; $ErrorActionPreference = 'Stop'; try {{ {script}; exit 0 }} catch {{ exit 1 }}";
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(guarded));
        return RunAsync(@"WindowsPowerShell\v1.0\powershell.exe", $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -WindowStyle Hidden -EncodedCommand {encoded}", problem);
    }
}
