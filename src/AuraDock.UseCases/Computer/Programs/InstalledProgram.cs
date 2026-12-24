namespace AuraDock.UseCases.Computer.Programs;

public sealed record InstalledProgram(string Id, string Name, string Publisher, long Bytes, DateOnly? InstalledAt, bool IsStoreApp, string UninstallCommand);
