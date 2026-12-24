using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.UseCases.Computer.Programs;

namespace AuraDock.Desktop.Features.Preferences.Programs;

public partial class ProgramsView : UserControl
{
    private static readonly (string Text, ProgramSort Sort)[] Sorts = [(T("Name"), ProgramSort.Name), (T("Size"), ProgramSort.Size), (T("Date"), ProgramSort.Date)];

    private readonly IInstalledPrograms programs;
    private readonly Window owner;
    private IReadOnlyList<InstalledProgram> all = [];
    private ProgramSort sort = ProgramSort.Name;

    internal ProgramsView(IInstalledPrograms programs, Window owner)
    {
        this.programs = programs;
        this.owner = owner;
        InitializeComponent();
        SearchInput.TextChanged += (_, _) => Render();
        ProgramsList.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnUninstallClicked));
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        StatusText.Text = T("Loading…");
        await PreferenceGuard.TryAsync(async () => all = await programs.GetAllAsync(), this);
        Render();
    }

    private void Render()
    {
        var visible = ProgramList.Filter(all, SearchInput.Text, sort);
        ProgramsList.ItemsSource = visible.Select(program => new ProgramViewModel(program)).ToList();
        StatusText.Text = visible.Count == 1 ? "1 app" : $"{visible.Count} apps";
        SortOptions.Children.Clear();
        foreach (var (text, option) in Sorts)
        {
            SortOptions.Children.Add(PillButton.Create(text, () =>
            {
                sort = option;
                Render();
            }, sort == option));
        }
    }

    private async void OnUninstallClicked(object sender, RoutedEventArgs arguments)
    {
        if ((arguments.OriginalSource as FrameworkElement)?.DataContext is not ProgramViewModel { Program: var program }) return;
        var explanation = program.IsStoreApp ? T("The app and its data on this PC will be removed.") : T("The uninstaller of the app itself will be opened.");
        if (!Confirmation.Ask(owner, T($"Uninstall {program.Name}?\n\n{explanation}"), T("Installed apps"), true)) return;

        ProgramsList.IsEnabled = false;
        StatusText.Text = T($"Uninstalling {program.Name}…");
        await PreferenceGuard.TryAsync(() => programs.UninstallAsync(program), this);
        ProgramsList.IsEnabled = true;
        await LoadAsync();
    }
}
