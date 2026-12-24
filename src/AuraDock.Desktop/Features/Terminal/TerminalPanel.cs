using System.IO;
using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Features.Terminal.Painting;
using AuraDock.UseCases.Terminal.Sessions;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Desktop.Features.Terminal;

// A terminal inside another window, always in the folder that the window shows.
internal sealed class TerminalPanel : Border
{
    private readonly TerminalServices services;
    private readonly TerminalPane pane;
    private readonly FolderSync sync;

    public TerminalPanel(TerminalProfile profile, string folder, TerminalServices services, TerminalActions actions)
    {
        this.services = services;
        pane = new TerminalPane(profile, folder, services, actions);
        sync = new FolderSync(folder);
        Child = pane;
        TerminalColors.Apply(Resources, services.Preferences.Settings);
        SetResourceReference(BackgroundProperty, "TerminalBack");
        SetResourceReference(System.Windows.Documents.TextElement.ForegroundProperty, "Ink");
        pane.Updated += Synchronize;
        pane.Ended += () => Ended?.Invoke();
        sync.Moved += OnMoved;
        services.Preferences.Changed += OnSettingsChanged;
    }

    // The person went to another folder in the shell.
    public event Action<string>? FolderChanged;
    public event Action? Ended;

    public bool IsBusy => pane.IsBusy;

    public void FocusShell() => pane.Focus();

    public void Follow(string path)
    {
        if (ShellFolder.FromWindows(pane.Profile, path) is not { } folder) return;
        sync.Follow(folder);
        Synchronize();
    }

    public void Close()
    {
        services.Preferences.Changed -= OnSettingsChanged;
        pane.Close();
    }

    private void Synchronize()
    {
        // While a command runs, the folder can be of another computer or change many times.
        if (pane.IsBusy) return;
        if (sync.Update(pane.Folder, pane.IsFree) is { } folder && ShellFolder.CreateCommand(pane.Profile.Shell, folder) is { } command) pane.Run(command);
    }

    private void OnMoved(string folder)
    {
        var path = ShellFolder.ToWindows(pane.Profile, folder);
        if (pane.Profile.IsLinux || Directory.Exists(path)) FolderChanged?.Invoke(path);
    }

    private void OnSettingsChanged() => Dispatcher.BeginInvoke(() =>
    {
        TerminalColors.Apply(Resources, services.Preferences.Settings);
        pane.ApplySettings();
    });
}
