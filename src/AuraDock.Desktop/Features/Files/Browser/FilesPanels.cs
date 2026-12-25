using System.Windows.Input;
using AuraDock.Desktop.Features.Files.Previews;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Desktop.Features.Terminal;
using AuraDock.Domain.Files.Places;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

// The panels around the folder: the information of what is selected and the terminal.
internal sealed class FilesPanels
{
    private readonly PanelSlot informationSlot;
    private readonly PanelSlot terminalSlot;
    private readonly IFolderViewRepository repository;
    private readonly InformationPanel information;
    private readonly Func<string, Action<string>, TerminalPanel> createTerminal;
    private readonly Func<FolderPanes> getPanes;
    private TerminalPanel? terminal;

    public FilesPanels(PanelSlot informationSlot, PanelSlot terminalSlot, FilesServices services, Func<string, Action<string>, TerminalPanel> createTerminal, Func<FolderPanes> getPanes)
    {
        this.informationSlot = informationSlot;
        this.terminalSlot = terminalSlot;
        this.createTerminal = createTerminal;
        this.getPanes = getPanes;
        repository = services.FolderView;
        information = new InformationPanel(services.Tools);
        informationSlot.SetContent(information);
        if (repository.Load().ShowsInformation) informationSlot.Open();
    }

    public bool IsTerminalFocused => terminal is { IsKeyboardFocusWithin: true };
    public bool IsBusy => terminal is { IsBusy: true };

    private FolderView Folder => getPanes().Active;

    public bool TryRun(ModifierKeys modifiers, Key key)
    {
        switch (key, modifiers)
        {
            case (Key.F3, ModifierKeys.None): getPanes().ToggleSplit(); return true;
            case (Key.F3, ModifierKeys.Control): getPanes().FocusOther(); return true;
            case (Key.F4, ModifierKeys.None): ToggleTerminal(); return true;
            case (Key.F11, ModifierKeys.None): ToggleInformation(); return true;
            default: return false;
        }
    }

    public IReadOnlyList<MenuEntry> CreateEntries() =>
    [
        new(getPanes().IsSplit ? T("Close this side") : T("Split the window"), getPanes().ToggleSplit, "F3"),
        new(informationSlot.IsOpen ? T("Hide the information") : T("Show the information"), ToggleInformation, "F11"),
        new(terminalSlot.IsOpen ? T("Hide the terminal") : T("Show the terminal"), ToggleTerminal, "F4")
    ];

    // Another folder, another side or another tab.
    public void Update()
    {
        UpdateInformation();
        if (terminalSlot.IsOpen) terminal?.Follow(Folder.ViewModel.CurrentPath);
    }

    public void UpdateInformation()
    {
        if (informationSlot.IsOpen) information.Show(Folder.Selection, Folder.ViewModel);
    }

    // The icons have the color of the theme.
    public void RedrawInformation()
    {
        information.Clear();
        UpdateInformation();
    }

    public void Close()
    {
        Save();
        information.Clear();
        terminal?.Close();
    }

    private void ToggleInformation()
    {
        if (informationSlot.IsOpen)
        {
            informationSlot.Close();
            information.Clear();
        }
        else
        {
            informationSlot.Open();
            UpdateInformation();
        }
        Save();
    }

    private void ToggleTerminal()
    {
        if (terminalSlot.IsOpen)
        {
            // The shell stays as it is, for when the panel comes back.
            terminalSlot.Close();
            Folder.FocusItems();
            return;
        }
        if (terminal is null) StartTerminal();
        terminalSlot.Open();
        terminal!.Follow(Folder.ViewModel.CurrentPath);
        terminal.FocusShell();
    }

    private void StartTerminal()
    {
        terminal = createTerminal(Folder.ViewModel.CurrentPath, Visit);
        terminal.FolderChanged += Visit;
        terminal.Ended += OnTerminalEnded;
        terminalSlot.SetContent(terminal);
    }

    private void OnTerminalEnded()
    {
        terminal?.Close();
        terminal = null;
        terminalSlot.SetContent(null);
        terminalSlot.Close();
        Folder.FocusItems();
    }

    private void Visit(string path)
    {
        if (!LocationPath.Same(path, Folder.ViewModel.CurrentPath)) Folder.ViewModel.Visit(path);
    }

    // A terminal in every new window would cost memory, so only its size is remembered.
    private void Save() => repository.Save(repository.Load() with { ShowsInformation = informationSlot.IsOpen, InformationWidth = informationSlot.Size, TerminalHeight = terminalSlot.Size });
}
