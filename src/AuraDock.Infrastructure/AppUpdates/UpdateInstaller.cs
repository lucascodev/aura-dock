using System.ComponentModel;
using System.Diagnostics;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Infrastructure.AppUpdates;

public sealed class UpdateInstaller(UpdateDownload download, string applicationFolder) : IUpdateInstaller
{
    // Shows only the progress, and opens the dock again at the end. The last one is ours: see installer/AuraDock.iss.
    private static readonly string[] Arguments = ["/SILENT", "/NORESTART", "/REOPEN=1"];

    public static string DownloadFolder { get; } = Path.Combine(Path.GetTempPath(), "AuraDock-update");

    // The installer leaves its uninstaller next to the program.
    public bool CanInstall => File.Exists(Path.Combine(applicationFolder, "unins000.exe"));

    public async Task InstallAsync(ReleaseFile installer)
    {
        await using var file = await download.GetAsync(installer).ConfigureAwait(false);
        try
        {
            using var process = Process.Start(new ProcessStartInfo(file.Name, Arguments) { UseShellExecute = false });
        }
        catch (Win32Exception exception)
        {
            throw new UpdateFailedException(T("Windows did not open the installer of the new version."), exception);
        }
    }
}
