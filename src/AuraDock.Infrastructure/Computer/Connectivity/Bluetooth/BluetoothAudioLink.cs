namespace AuraDock.Infrastructure.Computer.Connectivity.Bluetooth;

// One audio service of a device, such as music or calls.
internal sealed record BluetoothAudioLink(string DeviceId, string Name, Guid Container);
