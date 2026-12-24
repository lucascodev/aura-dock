namespace AuraDock.UseCases.Computer.Connectivity.Bluetooth;

public static class BluetoothKinds
{
    // The first match wins, because a headset is also an audio device.
    private static readonly (string Word, BluetoothKind Kind)[] Words =
    [
        ("Keyboard", BluetoothKind.Keyboard),
        ("Mouse", BluetoothKind.Mouse),
        ("Gam", BluetoothKind.Controller),
        ("Phone", BluetoothKind.Phone),
        ("Headset", BluetoothKind.Headphones),
        ("Speaker", BluetoothKind.Speaker),
        ("Audio", BluetoothKind.Speaker),
        ("Computer", BluetoothKind.Computer)
    ];

    // Windows describes a device with words such as "Audio.Headphone".
    public static BluetoothKind Find(IEnumerable<string> categories)
    {
        var text = string.Join(' ', categories);
        if (text.Contains("Headphone", StringComparison.OrdinalIgnoreCase)) return BluetoothKind.Headphones;
        return Words.FirstOrDefault(word => text.Contains(word.Word, StringComparison.OrdinalIgnoreCase)).Kind;
    }
}
