using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Text;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed class FilesCommands(Window window, FilesViewModel viewModel, FilesServices services, ShellTheme theme, FilesActions actions)
    : FolderCommands(window, viewModel, services, theme, actions)
{
    private readonly FilesServices services = services;
    private readonly FilesViewModel viewModel = viewModel;
    private readonly ShellTheme theme = theme;
    private readonly Window window = window;

    public async void GoTo(string address) => await RunAsync(() => viewModel.GoToAsync(address));

    public void ConnectToServer()
    {
        var dialog = new TextPromptWindow(T("Connect to server"), @"\\", theme, T("\\\\server\\folder")) { Owner = window };
        if (dialog.ShowDialog() != true) return;
        var address = LocationPath.Normalize(dialog.Value);
        GoTo(address.StartsWith(@"\\", StringComparison.Ordinal) ? address : $@"\\{address}");
    }

    // Nothing when the person gives up.
    public NamePattern? AskPattern(IReadOnlyList<string> names)
    {
        var dialog = new PatternWindow(names, theme) { Owner = window };
        return dialog.ShowDialog() == true ? dialog.Pattern : null;
    }

    public async void SignIn()
    {
        await RunAsync(() => services.Network.SignInAsync(viewModel.CurrentPath));
        viewModel.Load();
    }

    public void MapDrive() => Run(services.Network.OpenMapDriveDialog);

    public void DisconnectDrive(string drive)
    {
        Run(() => services.Network.DisconnectDrive(drive));
        viewModel.RefreshIfFast();
    }

    public void Eject(string drive) => Run(() => services.Tools.Eject(drive));
}
