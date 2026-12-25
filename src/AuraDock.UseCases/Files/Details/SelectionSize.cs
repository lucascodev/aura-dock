namespace AuraDock.UseCases.Files.Details;

// The folders are the selected ones and the ones inside them.
public sealed record SelectionSize(long Bytes, int Files, int Folders, IReadOnlyList<MeasuredItem> Largest, int Unread);
