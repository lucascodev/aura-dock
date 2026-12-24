namespace AuraDock.UseCases.Computer.Programs;

public sealed record StartupApp(string Id, string Name, string Command, bool IsShortcut, bool IsEnabled);
