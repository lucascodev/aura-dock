namespace AuraDock.UseCases.Terminal.Commands;

public sealed record HistoryEntry(string Text, string Folder, DateTime When);
