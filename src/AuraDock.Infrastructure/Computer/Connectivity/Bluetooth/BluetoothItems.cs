using AuraDock.UseCases.Computer.Connectivity.Bluetooth;
using Windows.Devices.Enumeration;

namespace AuraDock.Infrastructure.Computer.Connectivity.Bluetooth;

internal static class BluetoothItems
{
    public const string ConnectedProperty = "System.Devices.Aep.IsConnected";
    public const string ContainerProperty = "System.Devices.Aep.ContainerId";
    public const string CategoryProperty = "System.Devices.Aep.Category";

    public static readonly string[] Properties = [ConnectedProperty, ContainerProperty, CategoryProperty];

    public static IReadOnlyList<BluetoothItem> Create(IEnumerable<DeviceInformation> devices, bool isPaired) => devices
        .Where(device => !string.IsNullOrWhiteSpace(device.Name))
        .Select(device => new BluetoothItem(device.Id, device.Name, isPaired, Read(device, ConnectedProperty) is true) { Kind = BluetoothKinds.Find(Read(device, CategoryProperty) as string[] ?? []) })
        // A device with both kinds of Bluetooth appears twice.
        .GroupBy(device => device.Name)
        .Select(group => group.OrderByDescending(device => device.IsConnected).ThenByDescending(device => device.Kind != BluetoothKind.Other).First())
        .OrderByDescending(device => device.IsConnected)
        .ThenBy(device => device.Name, StringComparer.CurrentCultureIgnoreCase)
        .ToList();

    public static object? Read(DeviceInformation device, string property) => device.Properties.TryGetValue(property, out var value) ? value : null;
}
