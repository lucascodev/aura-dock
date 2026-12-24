using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.Preferences.Storage;
using AuraDock.UseCases.Computer.Graphics;
using AuraDock.UseCases.Computer.Switches;
using AuraDock.UseCases.Files.Locations;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Desktop.Features.Preferences.Games;

internal sealed class GamesPage(IGraphicsOptions options, IPersonalFolders personalFolders, IFileTransfer transfer, PageContext page) : IPreferencePage
{
    private readonly GraphicsRows graphics = new(options, page.Owner);
    private readonly FolderRows folders = new(personalFolders, transfer, page.Owner);

    public PreferencePage Create() => new(T("Games"), "\uE7FC", "#30D158", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        page.CreateSwitch(T("Game Mode"), WindowsSwitch.GameMode, T("Gives priority to the open game.")),
        page.CreateSwitch(T("Controller button opens the Game Bar"), WindowsSwitch.GameBarButton),
        CreateGraphics(T("Optimize games in a window"), GraphicsOption.WindowedGames, T("Less delay. Takes effect after reopening the game.")),
        CreateGraphics(T("Variable refresh rate"), GraphicsOption.VariableRefreshRate, T("Only has effect on compatible monitors.")),
        new HeadingRow(T("Recording")),
        page.CreateSwitch(T("Allow recording games"), WindowsSwitch.GameCapture, T("Win+Alt+R records.")),
        page.CreateSwitch(T("Always record in the background"), WindowsSwitch.BackgroundRecording, T("Keeps the last moments of the game, and costs performance.")),
        page.CreateSwitch(T("Record the sound"), WindowsSwitch.RecordingSound),
        page.CreateSwitch(T("Show the pointer in the recording"), WindowsSwitch.RecordingCursor),
        folders.CreateCaptures(),
        ..graphics.Create(),
        new HeadingRow(T("More options")),
        page.Link(T("Recording quality"), "gaming-gamedvr")
    ];

    private SwitchRow CreateGraphics(string label, GraphicsOption option, string note) =>
        SwitchRow.Create(label, () => options.Get(option), value => options.Set(option, value), note);
}
