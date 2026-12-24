using AuraDock.Infrastructure.Native.Audio;

namespace AuraDock.Infrastructure.Computer.Sound;

internal static class AudioEndpoints
{
    public const int OutputFlow = 0;
    public const int InputFlow = 1;
    public const int MultimediaRole = 1;
    private const int AllContexts = 0x17;

    public static IMMDeviceEnumerator CreateEnumerator() => (IMMDeviceEnumerator)(object)new MMDeviceEnumerator();

    public static IMMDevice GetDefault(int flow)
    {
        CreateEnumerator().GetDefaultAudioEndpoint(flow, MultimediaRole, out var device);
        return device;
    }

    public static T Activate<T>(IMMDevice device) where T : class
    {
        var id = typeof(T).GUID;
        device.Activate(ref id, AllContexts, 0, out var instance);
        return (T)instance;
    }
}
