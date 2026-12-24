namespace AuraDock.UseCases.Storage.Cleaning;

public sealed record ProjectLeftover(string Path, string Project, string Name, long Bytes, DateTime LastChange);
