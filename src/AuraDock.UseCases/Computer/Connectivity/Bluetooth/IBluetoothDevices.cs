namespace AuraDock.UseCases.Computer.Connectivity.Bluetooth;

public interface IBluetoothDevices
{
    Task<IReadOnlyList<BluetoothItem>> GetPairedAsync();
    // Tells the whole list each time that a new device answers, from another thread. Disposing ends the search.
    IDisposable Search(Action<IReadOnlyList<BluetoothItem>> changed);
    // False when the device does not answer.
    Task<bool> ConnectAsync(BluetoothItem item);
    Task<bool> DisconnectAsync(BluetoothItem item);
    // The answer to the question is null when the person gives up.
    Task<bool> PairAsync(BluetoothItem item, Func<PairingQuestion, Task<string?>> ask);
    Task RemoveAsync(BluetoothItem item);
}
