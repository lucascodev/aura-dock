using AuraDock.UseCases.Computer.Connectivity.Bluetooth;
using Windows.Devices.Enumeration;

namespace AuraDock.Infrastructure.Computer.Connectivity.Bluetooth;

internal sealed class BluetoothSearch : IDisposable
{
    private readonly Dictionary<string, DeviceInformation> devices = [];
    private readonly Lock access = new();
    private readonly DeviceWatcher watcher;
    private readonly Action<IReadOnlyList<BluetoothItem>> changed;
    private bool isStopped;

    public BluetoothSearch(DeviceWatcher watcher, Action<IReadOnlyList<BluetoothItem>> changed)
    {
        this.watcher = watcher;
        this.changed = changed;
        watcher.Added += (_, device) => Change(() => devices[device.Id] = device);
        // The name often comes some seconds after the device.
        watcher.Updated += (_, update) => Change(() =>
        {
            if (devices.TryGetValue(update.Id, out var device)) device.Update(update);
        });
        watcher.Removed += (_, update) => Change(() => devices.Remove(update.Id));
        watcher.Start();
    }

    public void Dispose()
    {
        lock (access)
        {
            if (isStopped) return;
            isStopped = true;
        }
        if (watcher.Status is DeviceWatcherStatus.Started or DeviceWatcherStatus.EnumerationCompleted) watcher.Stop();
    }

    private void Change(Action change)
    {
        IReadOnlyList<BluetoothItem> current;
        lock (access)
        {
            if (isStopped) return;
            change();
            current = BluetoothItems.Create(devices.Values, false);
        }
        changed(current);
    }
}
