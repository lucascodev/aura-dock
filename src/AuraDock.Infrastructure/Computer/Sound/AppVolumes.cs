using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Audio;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.UseCases.Computer.Sound;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Infrastructure.Computer.Sound;

public sealed class AppVolumes(IAppTitleResolver titles) : IAppVolumes
{
    private const int ExpiredState = 2;

    public IReadOnlyList<AppVolume> GetAll()
    {
        try
        {
            return ReadSessions()
                .GroupBy(session => session.Path, StringComparer.OrdinalIgnoreCase)
                .Select(group => new AppVolume(group.Key, titles.Resolve(group.Key), group.Max(session => GetLevel(session.Volume)), group.All(session => IsMuted(session.Volume))))
                .OrderBy(app => app.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
        catch (COMException)
        {
            return [];
        }
    }

    // Raising the volume of a silenced app is asking to hear it.
    public void SetLevel(string processPath, double level)
    {
        var context = Guid.Empty;
        foreach (var (path, volume) in ReadSessions())
        {
            if (!path.Equals(processPath, StringComparison.OrdinalIgnoreCase)) continue;
            volume.SetMasterVolume((float)Math.Clamp(level, 0, 1), ref context);
            if (level > 0) volume.SetMute(false, ref context);
        }
    }

    private static List<(string Path, ISimpleAudioVolume Volume)> ReadSessions()
    {
        var manager = AudioEndpoints.Activate<IAudioSessionManager2>(AudioEndpoints.GetDefault(AudioEndpoints.OutputFlow));
        manager.GetSessionEnumerator(out var sessions);
        sessions.GetCount(out var count);
        var result = new List<(string, ISimpleAudioVolume)>();
        for (var index = 0; index < count; index++)
        {
            sessions.GetSession(index, out var session);
            var control = (IAudioSessionControl2)session;
            control.GetState(out var state);
            control.GetProcessId(out var processId);
            // The sounds of Windows itself have no process.
            if (state == ExpiredState || processId == 0) continue;
            var path = ProcessPath.Get(processId);
            if (path.Length > 0) result.Add((path, (ISimpleAudioVolume)session));
        }
        return result;
    }

    private static double GetLevel(ISimpleAudioVolume volume)
    {
        volume.GetMasterVolume(out var level);
        return level;
    }

    private static bool IsMuted(ISimpleAudioVolume volume)
    {
        volume.GetMute(out var isMuted);
        return isMuted;
    }
}
