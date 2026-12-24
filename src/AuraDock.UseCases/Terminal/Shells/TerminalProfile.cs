namespace AuraDock.UseCases.Terminal.Shells;

public sealed record TerminalProfile
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Executable { get; init; } = "";
    public string Arguments { get; init; } = "";
    public ShellKind Shell { get; init; }
    public string Color { get; init; } = "#8E8E93";
    // Empty for everything that runs in Windows itself.
    public string Distribution { get; init; } = "";
    public bool IsCustom { get; init; }

    public bool IsLinux => Distribution.Length > 0;

    // The first word is the program. A path with spaces needs quotes around it.
    public static TerminalProfile FromCommand(string name, string command)
    {
        command = command.Trim();
        var end = command.StartsWith('"') ? command.IndexOf('"', 1) : command.IndexOf(' ');
        var executable = end < 0 ? command.Trim('"') : command[..end].Trim('"');
        var arguments = end < 0 ? "" : command[(end + 1)..].Trim();
        return new TerminalProfile { Id = $"custom:{name}", Name = name, Executable = executable, Arguments = arguments, IsCustom = true };
    }
}
