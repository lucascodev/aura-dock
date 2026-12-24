namespace AuraDock.UseCases.Computer.Connectivity.Bluetooth;

public sealed record BluetoothItem(string Id, string Name, bool IsPaired, bool IsConnected)
{
    public BluetoothKind Kind { get; init; }

    // Only audio devices wait for a request. Mice, keyboards and controllers connect by themselves.
    public bool CanConnect { get; init; }
}
