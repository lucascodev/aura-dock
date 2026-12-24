namespace AuraDock.UseCases.Files.Transfer;

// The items are only the ones that took a new place. What replaced or joined another item is not among them, because it cannot be told apart anymore.
public sealed record TransferResult(IReadOnlyList<TransferredItem> Items, bool HasLoss, bool WasStopped)
{
    public static TransferResult Nothing { get; } = new([], false, false);
}
