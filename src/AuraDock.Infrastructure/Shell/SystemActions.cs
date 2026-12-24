using System.Diagnostics;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Shortcuts;
using AuraDock.UseCases.Shell;

namespace AuraDock.Infrastructure.Shell;

public sealed class SystemActions : ISystemActions
{
    public void OpenSettings(string page = "") => Start($"ms-settings:{page}");
    public void OpenTaskManager() => SystemProgram.Open("taskmgr.exe");
    public void OpenScreenCapture() => Start("ms-screenclip:");
    public void OpenStore() => Start("ms-windows-store:");
    public void OpenDiskCleanup() => Process.Start(new ProcessStartInfo(SystemProgram.GetPath("cleanmgr.exe"), $"/d {Path.GetPathRoot(Environment.SystemDirectory)![..2]}") { UseShellExecute = true, Verb = "runas" })?.Dispose();
    public void OpenRunDialog() => KeyboardShortcut.PressWithWindows('R');
    public void SignOut() => SystemProgram.Open("shutdown.exe", "/l");
    public void Lock() => User32.LockWorkStation();
    public void Suspend() => PowrProf.SetSuspendState(false, false, false);
    public void Restart() => SystemProgram.Open("shutdown.exe", "/r /t 0");
    public void ShutDown() => SystemProgram.Open("shutdown.exe", "/s /t 0");

    public void OpenAddress(string address)
    {
        if (!WebAddress.IsSafe(address)) throw new InvalidOperationException(T("Only http and https addresses can be opened."));
        Start(address);
    }

    private static void Start(string target) =>
        Process.Start(new ProcessStartInfo(target) { UseShellExecute = true, WindowStyle = ProcessWindowStyle.Normal })?.Dispose();
}
