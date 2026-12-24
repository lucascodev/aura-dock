using System.Windows.Input;
using AuraDock.Desktop.Features.Files.Previews;
using AuraDock.Desktop.Features.Menus;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

// The panels around the folder.
internal sealed class FilesPanels
{
    private readonly PanelSlot informationSlot;
    private readonly IFolderViewRepository repository;
    private readonly InformationPanel information;
    private readonly Func<FolderPanes> getPanes;

    public FilesPanels(PanelSlot informationSlot, FilesServices services, Func<FolderPanes> getPanes)
    {
        this.informationSlot = informationSlot;
        this.getPanes = getPanes;
        repository = services.FolderView;
        information = new InformationPanel(services.Tools);
        informationSlot.SetContent(information);
        if (repository.Load().ShowsInformation) informationSlot.Open();
    }

    private FolderView Folder => getPanes().Active;

    public bool TryRun(ModifierKeys modifiers, Key key)
    {
        switch (key, modifiers)
        {
            case (Key.F3, ModifierKeys.None): getPanes().ToggleSplit(); return true;
            case (Key.F3, ModifierKeys.Control): getPanes().FocusOther(); return true;
            case (Key.F11, ModifierKeys.None): ToggleInformation(); return true;
            default: return false;
        }
    }

    public IReadOnlyList<MenuEntry> CreateEntries() =>
    [
        new(getPanes().IsSplit ? T("Close this side") : T("Split the window"), getPanes().ToggleSplit, "F3"),
        new(informationSlot.IsOpen ? T("Hide the information") : T("Show the information"), ToggleInformation, "F11")
    ];

    // Another folder, another side or another tab.
    public void Update()
    {
        UpdateInformation();
    }

    public void UpdateInformation()
    {
        if (informationSlot.IsOpen) information.Show(Folder.Selection, Folder.ViewModel);
    }

    public void Close()
    {
        Save();
        information.Clear();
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

    private void Save() => repository.Save(repository.Load() with { ShowsInformation = informationSlot.IsOpen, InformationWidth = informationSlot.Size });
}
