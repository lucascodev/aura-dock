using AuraDock.Infrastructure.Files.Browsing;
using AuraDock.UseCases.Terminal.Sessions;
using AuraDock.UseCases.Terminal.Shells;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Terminal;

public sealed class ShellLauncher(string applicationFolder) : IShellLauncher
{
    private const string PowerShellColor = "#5391FE";
    private const string LinuxColor = "#F5C55B";

    private readonly string scripts = Path.Combine(applicationFolder, "Terminal", "Scripts");

    public IReadOnlyList<TerminalProfile> FindInstalled()
    {
        var system = Environment.GetFolderPath(Environment.SpecialFolder.System);
        var profiles = new List<TerminalProfile>();
        if (FindNewPowerShell() is { } core) profiles.Add(new TerminalProfile { Id = "pwsh", Name = "PowerShell 7", Executable = core, Shell = ShellKind.PowerShell, Color = PowerShellColor });
        profiles.Add(new TerminalProfile { Id = "powershell", Name = "PowerShell", Executable = Path.Combine(system, @"WindowsPowerShell\v1.0\powershell.exe"), Shell = ShellKind.PowerShell, Color = PowerShellColor });
        profiles.Add(new TerminalProfile { Id = "cmd", Name = T("Command Prompt"), Executable = Path.Combine(system, "cmd.exe"), Shell = ShellKind.Cmd, Color = "#8E8E93" });
        if (FindGitBash() is { } bash) profiles.Add(new TerminalProfile { Id = "gitbash", Name = "Git Bash", Executable = bash, Shell = ShellKind.Bash, Color = "#F05133" });
        // The distributions of Docker have no shell for people.
        profiles.AddRange(LinuxDistributionCatalog.GetNames()
            .Where(name => !name.StartsWith("docker-desktop", StringComparison.OrdinalIgnoreCase))
            .Select(name => new TerminalProfile { Id = $"wsl:{name}", Name = name, Executable = Path.Combine(system, "wsl.exe"), Shell = ShellKind.Bash, Color = LinuxColor, Distribution = name }));
        return profiles;
    }

    public ITerminalConnection Create(TerminalProfile profile, string folder, int columns, int rows, bool usesIntegration) =>
        new WindowsConsoleConnection(CreateLaunch(profile, folder, usesIntegration), columns, rows);

    private ShellLaunch CreateLaunch(TerminalProfile profile, string folder, bool usesIntegration)
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var environment = new Dictionary<string, string> { ["TERM_PROGRAM"] = "AuraDock", ["COLORTERM"] = "truecolor", ["AURADOCK_SUGGESTIONS"] = "1" };
        var arguments = profile.Arguments;
        if (profile.IsLinux)
        {
            arguments = $"-d \"{profile.Distribution}\" --cd \"{(folder.StartsWith('/') && !folder.Contains('"') ? folder : "~")}\"";
            if (usesIntegration) arguments += $" --exec sh \"{ToLinux(Path.Combine(scripts, "linux.sh"))}\"";
            folder = home;
        }
        else if (usesIntegration)
        {
            switch (profile.Shell)
            {
                case ShellKind.PowerShell:
                    arguments = $"-NoLogo -NoExit -Command \". ([scriptblock]::Create([IO.File]::ReadAllText('{Path.Combine(scripts, "powershell.ps1").Replace("'", "''")}')))\"";
                    break;
                case ShellKind.Bash:
                    arguments = $"--rcfile \"{Path.Combine(scripts, "bash.sh").Replace('\\', '/')}\" -i";
                    break;
                case ShellKind.Cmd:
                    // The prompt itself can carry the marks, because this shell has no start file to change.
                    environment["PROMPT"] = @"$e]9;9;$P$e\$e]133;A$e\$P$G$e]133;B$e\";
                    break;
            }
        }
        else if (profile.Shell == ShellKind.Bash)
        {
            arguments = "--login -i";
        }
        return new ShellLaunch($"\"{profile.Executable}\" {arguments}".TrimEnd(), Directory.Exists(folder) ? folder : home, environment);
    }

    // Linux sees the drives of Windows inside /mnt.
    private static string ToLinux(string path) => $"/mnt/{char.ToLowerInvariant(path[0])}{path[2..].Replace('\\', '/')}";

    private static string? FindNewPowerShell()
    {
        string[] places =
        [
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"PowerShell\7\pwsh.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WindowsApps\pwsh.exe")
        ];
        return places.FirstOrDefault(File.Exists);
    }

    private static string? FindGitBash()
    {
        using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\GitForWindows");
        string?[] folders =
        [
            key?.GetValue("InstallPath") as string,
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Git"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Git")
        ];
        return folders.Where(folder => !string.IsNullOrEmpty(folder)).Select(folder => Path.Combine(folder!, @"bin\bash.exe")).FirstOrDefault(File.Exists);
    }
}
