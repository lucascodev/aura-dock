using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Display;

namespace AuraDock.Infrastructure.Computer.Display;

public sealed class DisplayModes : IDisplayModes
{
    private const int CurrentMode = -1;
    private const int MinimumWidth = 1024;
    private const uint SaveMode = 0x1;
    private const uint SizeAndFrequencyFields = 0x80000 | 0x100000 | 0x400000;

    public DisplayMode GetCurrent()
    {
        var mode = DeviceMode.Create();
        User32.EnumDisplaySettingsW(null, CurrentMode, ref mode);
        return ToDisplayMode(mode);
    }

    public IReadOnlyList<DisplayMode> GetAll()
    {
        var modes = new HashSet<DisplayMode>();
        var mode = DeviceMode.Create();
        for (var index = 0; User32.EnumDisplaySettingsW(null, index, ref mode); index++)
        {
            if (mode.Width >= MinimumWidth) modes.Add(ToDisplayMode(mode));
        }
        return modes.OrderByDescending(item => (long)item.Width * item.Height).ThenByDescending(item => item.Width).ThenByDescending(item => item.Frequency).ToList();
    }

    public bool Try(DisplayMode mode) => Change(mode, 0);

    public void Keep(DisplayMode mode) => Change(mode, SaveMode);

    public void Revert() => User32.ChangeDisplaySettingsExW(null, (nint)0, 0, 0, 0);

    private static bool Change(DisplayMode target, uint flags)
    {
        var mode = DeviceMode.Create();
        mode.Width = (uint)target.Width;
        mode.Height = (uint)target.Height;
        mode.Frequency = (uint)target.Frequency;
        mode.Fields = SizeAndFrequencyFields;
        return User32.ChangeDisplaySettingsExW(null, ref mode, 0, flags, 0) == 0;
    }

    private static DisplayMode ToDisplayMode(DeviceMode mode) => new((int)mode.Width, (int)mode.Height, (int)mode.Frequency);
}
