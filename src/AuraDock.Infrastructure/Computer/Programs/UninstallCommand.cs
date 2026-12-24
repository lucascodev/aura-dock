namespace AuraDock.Infrastructure.Computer.Programs;

public static class UninstallCommand
{
    private const string Extension = ".exe";

    // Many installers register a path with spaces and no quotes.
    public static (string Program, string Arguments) Parse(string command)
    {
        var text = command.Trim();
        if (text.StartsWith('"'))
        {
            var end = text.IndexOf('"', 1);
            return end < 0 ? (text.Trim('"'), "") : (text[1..end], text[(end + 1)..].Trim());
        }
        var extension = text.IndexOf(Extension, StringComparison.OrdinalIgnoreCase);
        if (extension < 0) return (text, "");
        var length = extension + Extension.Length;
        var (program, arguments) = (text[..length], text[length..].Trim());
        var isInstaller = Path.GetFileNameWithoutExtension(program.Replace('\\', '/')).Equals("msiexec", StringComparison.OrdinalIgnoreCase);
        // The registered command of these packages opens the repair screen instead of removing.
        return isInstaller ? (program, arguments.Replace("/I{", "/X{", StringComparison.OrdinalIgnoreCase)) : (program, arguments);
    }
}
