using System.Text;
using AuraDock.UseCases.Common.Reliability;

namespace AuraDock.Infrastructure.Common.Configuration;

public sealed class ConfigurationFolder : IActivityLog
{
    private const string FolderName = "config";
    private const long MaximumLogBytes = 1024 * 1024;
    private readonly Lock logLock = new();

    public ConfigurationFolder(string applicationFolder)
    {
        FullPath = FindProjectFolder(applicationFolder)
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Aura Dock");
        Directory.CreateDirectory(FullPath);
        WallpapersFolder = FindWallpapers(applicationFolder);
        RotateLog();
    }

    public string FullPath { get; }
    public string ThemeFile => Path.Combine(FullPath, "theme.json");
    public string GetStyleFile(string style) => Path.Combine(FullPath, "state", $"style-{style.ToLowerInvariant()}.json");
    public string AppsFile => Path.Combine(FullPath, "apps.json");
    public string LauncherStateFile => Path.Combine(FullPath, "state", "launcher.json");
    public string DismissedNotificationsFile => Path.Combine(FullPath, "state", "notifications.json");
    public string DesktopLayoutFile => Path.Combine(FullPath, "state", "desktop.json");
    public string FolderViewFile => Path.Combine(FullPath, "state", "files.json");
    public string TagsFile => Path.Combine(FullPath, "state", "tags.json");
    public string WidgetsFile => Path.Combine(FullPath, "state", "widgets.json");
    public string NativeSnapBarFile => Path.Combine(FullPath, "state", "windows-snap-bar.txt");
    public string TaskbarStateFile => Path.Combine(FullPath, "state", "windows-taskbar.txt");
    public string AccountPhotoFile => Path.Combine(FullPath, "state", "account-photo");
    public string QuietFile => Path.Combine(FullPath, "state", "do-not-disturb.json");
    public string UpdateNoticeFile => Path.Combine(FullPath, "state", "update-notice.json");
    public string LanguageFile => Path.Combine(FullPath, "state", "language.json");
    public string PointersFolder => Path.Combine(FullPath, "pointers");
    public string ScreenColorsFile => Path.Combine(FullPath, "state", "screen-colors.json");
    public string WallpaperFile => Path.Combine(FullPath, "state", "wallpaper.json");
    public string WallpapersFolder { get; }
    public string TerminalFile => Path.Combine(FullPath, "terminal.json");
    public string TerminalHistoryFile => Path.Combine(FullPath, "state", "terminal-history.json");
    public string LogFile => Path.Combine(FullPath, "auradock.log");

    public void Log(string message)
    {
        try
        {
            lock (logLock) File.AppendAllText(LogFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}", Encoding.UTF8);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
    }

    // One old file is kept, for a problem that happened right before.
    private void RotateLog()
    {
        try
        {
            if (new FileInfo(LogFile) is { Exists: true, Length: > MaximumLogBytes }) File.Move(LogFile, LogFile + ".old", true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
    }

    private static string FindWallpapers(string applicationFolder)
    {
        var folder = applicationFolder.TrimEnd(Path.DirectorySeparatorChar);
        var project = Path.Combine(Path.GetDirectoryName(folder) ?? folder, "wallpapers");
        return Directory.Exists(project) ? project : Path.Combine(folder, "wallpapers");
    }

    private static string? FindProjectFolder(string applicationFolder)
    {
        var parent = Directory.GetParent(applicationFolder.TrimEnd(Path.DirectorySeparatorChar));
        if (parent is null) return null;
        var candidate = Path.Combine(parent.FullName, FolderName);
        return Directory.Exists(candidate) ? candidate : null;
    }
}
