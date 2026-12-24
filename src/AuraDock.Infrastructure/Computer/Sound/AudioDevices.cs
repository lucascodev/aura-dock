using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Audio;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.ShellObjects;
using AuraDock.UseCases.Computer.Sound;

namespace AuraDock.Infrastructure.Computer.Sound;

public sealed class AudioDevices : IAudioDevices
{
    private const int ActiveState = 1;
    private const int ReadAccess = 0;
    // Games, music and calls each follow their own default.
    private static readonly int[] Roles = [0, 1, 2];
    private static readonly PropertyKey FriendlyName = new(new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), 14);

    public IReadOnlyList<AudioDevice> GetAll(AudioFlow flow)
    {
        try
        {
            var defaultId = GetDefaultId(ToNative(flow));
            AudioEndpoints.CreateEnumerator().EnumAudioEndpoints(ToNative(flow), ActiveState, out var devices);
            devices.GetCount(out var count);
            var result = new List<AudioDevice>();
            for (uint index = 0; index < count; index++)
            {
                devices.Item(index, out var device);
                device.GetId(out var id);
                result.Add(new AudioDevice(id, ReadName(device), id == defaultId));
            }
            return result.OrderBy(device => device.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
        }
        catch (COMException)
        {
            return [];
        }
    }

    public void SetDefault(AudioDevice device)
    {
        var policy = (IPolicyConfig)(object)new PolicyConfigClient();
        foreach (var role in Roles) policy.SetDefaultEndpoint(device.Id, role);
    }

    public double? GetMicrophoneLevel()
    {
        try
        {
            AudioEndpoints.Activate<IAudioEndpointVolume>(AudioEndpoints.GetDefault(AudioEndpoints.InputFlow)).GetMasterVolumeLevelScalar(out var level);
            return level;
        }
        catch (COMException)
        {
            return null;
        }
    }

    public void SetMicrophoneLevel(double level)
    {
        var context = Guid.Empty;
        AudioEndpoints.Activate<IAudioEndpointVolume>(AudioEndpoints.GetDefault(AudioEndpoints.InputFlow)).SetMasterVolumeLevelScalar((float)Math.Clamp(level, 0, 1), ref context);
    }

    private static int ToNative(AudioFlow flow) => flow == AudioFlow.Output ? AudioEndpoints.OutputFlow : AudioEndpoints.InputFlow;

    // Without any device of this kind there is no default one either.
    private static string GetDefaultId(int flow)
    {
        try
        {
            AudioEndpoints.GetDefault(flow).GetId(out var id);
            return id;
        }
        catch (COMException)
        {
            return "";
        }
    }

    private static string ReadName(IMMDevice device)
    {
        const string unknown = "Dispositivo sem nome";
        device.OpenPropertyStore(ReadAccess, out var properties);
        var key = FriendlyName;
        if (properties.GetValue(ref key, out var value) != 0) return unknown;
        var name = value.Text;
        PropertyStores.PropVariantClear(ref value);
        return name.Length > 0 ? name : unknown;
    }
}
