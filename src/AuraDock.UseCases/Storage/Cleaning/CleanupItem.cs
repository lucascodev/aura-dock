namespace AuraDock.UseCases.Storage.Cleaning;

public sealed record CleanupItem(string Id, string Name, string Note, long Bytes, bool IsRecommended);
