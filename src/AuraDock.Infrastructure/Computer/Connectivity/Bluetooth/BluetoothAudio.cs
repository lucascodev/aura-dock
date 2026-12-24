using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Computer.Sound;
using AuraDock.Infrastructure.Native.Audio;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.ShellObjects;

namespace AuraDock.Infrastructure.Computer.Connectivity.Bluetooth;

// The audio driver is the one that opens and closes the connection with headphones and speakers.
internal static class BluetoothAudio
{
    private const int AllFlows = 2;
    private const int ActiveOrUnplugged = 0x1 | 0x8;
    private const int ReadAccess = 0;
    private const int ReconnectProperty = 0;
    private const int DisconnectProperty = 1;
    private static readonly Guid BluetoothProperties = new("7FA06C40-B8F6-4C7E-8556-E8C33A12E54D");
    private static readonly PropertyKey FriendlyName = new(new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), 14);
    private static readonly PropertyKey ContainerId = new(new Guid("8C7ED206-3F8A-4827-B3AB-AE9E1FAEFC6C"), 2);

    public static IReadOnlyList<BluetoothAudioLink> FindLinks()
    {
        var links = new List<BluetoothAudioLink>();
        try
        {
            AudioEndpoints.CreateEnumerator().EnumAudioEndpoints(AllFlows, ActiveOrUnplugged, out var devices);
            devices.GetCount(out var count);
            for (uint index = 0; index < count; index++)
            {
                devices.Item(index, out var endpoint);
                if (Read(endpoint) is { } link) links.Add(link);
            }
        }
        catch (COMException)
        {
            // Without the audio service there is nothing to connect.
        }
        return links;
    }

    public static void Request(BluetoothAudioLink link, bool isConnected)
    {
        try
        {
            AudioEndpoints.CreateEnumerator().GetDevice(link.DeviceId, out var device);
            var property = new StreamProperty { Set = BluetoothProperties, Id = isConnected ? ReconnectProperty : DisconnectProperty, Flags = StreamProperty.Get };
            AudioEndpoints.Activate<IKsControl>(device).KsProperty(ref property, Marshal.SizeOf<StreamProperty>(), 0, 0, out _);
        }
        catch (Exception exception) when (exception is COMException or InvalidCastException)
        {
            // A device has several services, and one of them refusing does not stop the others.
        }
    }

    private static BluetoothAudioLink? Read(IMMDevice endpoint)
    {
        try
        {
            AudioEndpoints.Activate<IDeviceTopology>(endpoint).GetConnector(0, out var connector);
            connector.GetDeviceIdConnectedTo(out var id);
            if (!id.Contains("bth", StringComparison.OrdinalIgnoreCase)) return null;
            endpoint.OpenPropertyStore(ReadAccess, out var properties);
            return new BluetoothAudioLink(id, Read(properties, FriendlyName, value => value.Text) ?? "", Read(properties, ContainerId, value => value.Identifier));
        }
        catch (Exception exception) when (exception is COMException or InvalidCastException)
        {
            return null;
        }
    }

    private static T? Read<T>(IPropertyStore properties, PropertyKey key, Func<PropertyValue, T> convert)
    {
        if (properties.GetValue(ref key, out var value) != 0) return default;
        var result = convert(value);
        PropertyStores.PropVariantClear(ref value);
        return result;
    }
}
