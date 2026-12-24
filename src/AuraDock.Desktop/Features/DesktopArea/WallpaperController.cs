using System.ComponentModel;
using System.IO;
using System.Windows.Threading;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Features.DesktopArea;

internal sealed class WallpaperController : IDisposable
{
    private readonly WallpaperRotation rotation;
    private readonly Action<string> log;
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(30) };
    private bool isUpdating;

    public WallpaperController(WallpaperRotation rotation, Action<string> log)
    {
        this.rotation = rotation;
        this.log = log;
        timer.Tick += async (_, _) => await UpdateAsync();
    }

    public void Start() => timer.Start();

    public void Dispose() => timer.Stop();

    // Windows converts the image before showing it, which takes a moment for large files.
    private async Task UpdateAsync()
    {
        if (isUpdating) return;
        isUpdating = true;
        try
        {
            await Task.Run(rotation.Update);
        }
        catch (Exception exception) when (exception is Win32Exception or IOException or UnauthorizedAccessException)
        {
            log($"Papel de parede, falha ao trocar: {exception.Message}");
        }
        finally
        {
            isUpdating = false;
        }
    }
}
