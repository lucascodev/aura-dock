using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Windowing;
using AuraDock.Infrastructure.Tray;
using AuraDock.UseCases.Shell;

namespace AuraDock.Infrastructure.Shell;

public sealed class Taskbar(ConfigurationFolder folder) : ITaskbar
{
    private const int GetState = 4;
    private const int SetState = 10;
    private const nint AutoHide = 1;

    public void Hide() => SetVisible(false);

    public void Show() => SetVisible(true);

    // The original choice is kept in a file, so it comes back even if Aura Dock was closed by force before.
    public void FreeSpace() => Try(() =>
    {
        var current = ReadState();
        if ((current & AutoHide) != 0) return;
        Directory.CreateDirectory(Path.GetDirectoryName(folder.TaskbarStateFile)!);
        File.WriteAllText(folder.TaskbarStateFile, current.ToString());
        WriteState(current | AutoHide);
    });

    public void RestoreSpace() => Try(() =>
    {
        if (!File.Exists(folder.TaskbarStateFile)) return;
        if (nint.TryParse(File.ReadAllText(folder.TaskbarStateFile), out var original)) WriteState(original);
        File.Delete(folder.TaskbarStateFile);
    });

    private static nint ReadState()
    {
        var data = CreateData(0);
        return Shell32.SHAppBarMessage(GetState, ref data);
    }

    private static void WriteState(nint state)
    {
        var data = CreateData(state);
        Shell32.SHAppBarMessage(SetState, ref data);
    }

    private static AppBarData CreateData(nint parameter) => new() { Length = Marshal.SizeOf<AppBarData>(), Window = Find(), Parameter = parameter };

    private static void SetVisible(bool visible)
    {
        var taskbar = Find();
        if (taskbar == 0 || User32.IsWindowVisible(taskbar) == visible) return;
        User32.ShowWindow(taskbar, visible ? User32.ShowCommand : User32.HideCommand);
    }

    private static nint Find() => NativeTrayWindow.Find();

    private void Try(Action change)
    {
        try
        {
            change();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            folder.Log($"Space of the Windows taskbar: {exception.Message}");
        }
    }
}
