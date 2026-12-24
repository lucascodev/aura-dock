using System.ComponentModel;
using System.Diagnostics;
using AuraDock.Domain.Docking;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Infrastructure.Launcher;

public sealed class AppLauncher(LaunchFocus focus) : IAppLauncher
{
    public void Launch(DockEntry entry)
    {
        var start = entry.IsShellItem
            ? new ProcessStartInfo(SystemProgram.Explorer, entry.Target)
            : new ProcessStartInfo(entry.Target);
        start.UseShellExecute = true;
        start.WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        focus.Begin();
        Process.Start(start)?.Dispose();
    }

    public void LaunchElevated(string target)
    {
        const int cancelledByUser = 1223;
        focus.Begin();
        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true, Verb = "runas" })?.Dispose();
        }
        catch (Win32Exception exception) when (exception.NativeErrorCode == cancelledByUser)
        {
        }
    }
}
