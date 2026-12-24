namespace AuraDock.UseCases.Terminal.Shells;

public sealed record ShellLaunch(string CommandLine, string Folder, IReadOnlyDictionary<string, string> Environment);
