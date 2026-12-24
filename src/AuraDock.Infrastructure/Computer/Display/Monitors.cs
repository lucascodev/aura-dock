using System.ComponentModel;
using System.Runtime.InteropServices;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Display;

namespace AuraDock.Infrastructure.Computer.Display;

public sealed class Monitors : IMonitors
{
    private const int CurrentMode = -1;
    private const uint PositionField = 0x20;
    private const uint SaveMode = 0x1;
    private const uint PrimaryMode = 0x10;
    private const uint WaitForAll = 0x10000000;

    public IReadOnlyList<DisplayMonitor> GetAll()
    {
        var paths = GetPaths();
        var result = new List<DisplayMonitor>();
        var info = CreateDevice();
        for (uint index = 0; DisplayConfig.EnumDisplayDevicesW(null, index, ref info, 0); index++, info = CreateDevice())
        {
            if ((info.Flags & DisplayDevice.AttachedFlag) == 0) continue;
            var mode = DeviceMode.Create();
            if (!User32.EnumDisplaySettingsW(info.Name, CurrentMode, ref mode)) continue;
            var bounds = new ScreenRect(mode.PositionX, mode.PositionY, mode.Width, mode.Height);
            var name = $"DisplayMonitor {result.Count + 1}";
            bool? usesHdr = null;
            if (paths.TryGetValue(info.Name, out var path))
            {
                name = ReadName(path) is { Length: > 0 } declared ? declared : name;
                usesHdr = ReadHdr(path);
            }
            result.Add(new DisplayMonitor(info.Name, name, bounds, (info.Flags & DisplayDevice.PrimaryFlag) != 0) { UsesHdr = usesHdr });
        }
        return result;
    }

    // Every change is prepared first and applied at once, because the positions only make sense together.
    public void Arrange(IReadOnlyList<DisplayMonitor> monitors)
    {
        foreach (var monitor in monitors)
        {
            var mode = DeviceMode.Create();
            mode.Fields = PositionField;
            mode.PositionX = (int)monitor.Bounds.Left;
            mode.PositionY = (int)monitor.Bounds.Top;
            Check(User32.ChangeDisplaySettingsExW(monitor.Device, ref mode, 0, SaveMode | WaitForAll | (monitor.IsPrimary ? PrimaryMode : 0), 0) == 0);
        }
        Check(User32.ChangeDisplaySettingsExW(null, (nint)0, 0, 0, 0) == 0);
    }

    public void SetHdr(string device, bool isOn)
    {
        if (!GetPaths().TryGetValue(device, out var path)) throw new InvalidOperationException(T("The monitor was not found."));
        var state = new DisplayColorState { IsEnabled = isOn ? 1u : 0 };
        state.Request = CreateRequest<DisplayColorState>(DisplayConfig.ColorStateType, path.TargetAdapter, path.TargetId);
        var result = DisplayConfig.DisplayConfigSetDeviceInfo(ref state);
        if (result != 0) throw new Win32Exception(result);
    }

    public DisplayScale? GetScale(string device)
    {
        if (!GetPaths().TryGetValue(device, out var path)) return null;
        var info = new DisplayScaleInfo { Request = CreateRequest<DisplayScaleInfo>(DisplayConfig.ScaleInfoType, path.SourceAdapter, path.SourceId) };
        return DisplayConfig.DisplayConfigGetDeviceInfo(ref info) == 0 ? new DisplayScale(info.Smallest, info.Current, info.Largest) : null;
    }

    public void SetScale(string device, int percent)
    {
        if (!GetPaths().TryGetValue(device, out var path) || GetScale(device) is not { } scale || !scale.Options.Contains(percent)) throw new InvalidOperationException(T("The monitor does not accept this scale."));
        var state = new DisplayScaleState { Request = CreateRequest<DisplayScaleState>(DisplayConfig.ScaleStateType, path.SourceAdapter, path.SourceId), Step = scale.GetStep(percent) };
        var result = DisplayConfig.DisplayConfigSetDeviceInfo(ref state);
        if (result != 0) throw new Win32Exception(result);
    }

    private static Dictionary<string, DisplayPath> GetPaths()
    {
        var result = new Dictionary<string, DisplayPath>();
        if (DisplayConfig.GetDisplayConfigBufferSizes(DisplayConfig.ActivePaths, out var pathCount, out var modeCount) != 0) return result;
        var paths = new DisplayPath[pathCount];
        var modes = new DisplayMode64[modeCount];
        if (DisplayConfig.QueryDisplayConfig(DisplayConfig.ActivePaths, ref pathCount, paths, ref modeCount, modes, 0) != 0) return result;
        foreach (var path in paths.Take((int)pathCount))
        {
            var source = new DisplaySourceName { Request = CreateRequest<DisplaySourceName>(DisplayConfig.SourceNameType, path.SourceAdapter, path.SourceId) };
            if (DisplayConfig.DisplayConfigGetDeviceInfo(ref source) == 0) result[source.Device] = path;
        }
        return result;
    }

    private static string ReadName(DisplayPath path)
    {
        var target = new DisplayTargetName { Request = CreateRequest<DisplayTargetName>(DisplayConfig.TargetNameType, path.TargetAdapter, path.TargetId) };
        return DisplayConfig.DisplayConfigGetDeviceInfo(ref target) == 0 ? target.Name : "";
    }

    private static bool? ReadHdr(DisplayPath path)
    {
        var color = new DisplayColorInfo { Request = CreateRequest<DisplayColorInfo>(DisplayConfig.ColorInfoType, path.TargetAdapter, path.TargetId) };
        if (DisplayConfig.DisplayConfigGetDeviceInfo(ref color) != 0 || (color.Flags & DisplayColorInfo.SupportedFlag) == 0) return null;
        return (color.Flags & DisplayColorInfo.EnabledFlag) != 0;
    }

    private static DisplayRequest CreateRequest<T>(uint type, long adapter, uint id) where T : struct =>
        new() { Type = type, Size = (uint)Marshal.SizeOf<T>(), Adapter = adapter, Id = id };

    private static DisplayDevice CreateDevice() => new() { Size = Marshal.SizeOf<DisplayDevice>(), Name = "", Description = "", Id = "", Key = "" };


    private static void Check(bool isAccepted)
    {
        if (!isAccepted) throw new InvalidOperationException(T("Windows refused this position of the monitors."));
    }
}
