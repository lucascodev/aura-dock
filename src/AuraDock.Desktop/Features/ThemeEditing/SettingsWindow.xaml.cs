using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Docking;
using AuraDock.Desktop.Features.ThemeEditing.Apps;
using AuraDock.Desktop.Features.ThemeEditing.Definitions;
using AuraDock.Domain.Theming.Presets;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing;

public partial class SettingsWindow : Window
{
    private static readonly SettingsSection AppsSection = new(T("Apps of the dock"), "\uECAA", []);

    private readonly ThemeEditor theme;
    private readonly DockItemsEditor dockItems;
    private readonly DockIconFactory icons;
    private readonly IconLoader loader;
    private readonly SidebarButtons buttons;
    private ShellTheme shown;

    internal SettingsWindow(ThemeEditor theme, DockItemsEditor dockItems, DockIconFactory icons, IconLoader loader)
    {
        this.theme = theme;
        this.dockItems = dockItems;
        this.icons = icons;
        this.loader = loader;
        InitializeComponent();
        buttons = new SidebarButtons(this, SidebarHandle, Toolbar);
        shown = theme.Theme;
        ApplyLook();
        SectionsList.ItemsSource = SettingsCatalog.Sections.Append(AppsSection).ToList();

        SourceInitialized += (_, _) => WindowGlass.Apply(this, theme.Theme.Files.Mode == ColorMode.Dark);
        SectionsList.SelectionChanged += (_, _) => ShowSection();
        CloseButton.Click += (_, _) => Close();
        MinimizeButton.Click += (_, _) => WindowState = WindowState.Minimized;
        SidebarHandle.MouseLeftButtonDown += (_, _) => DragMove();
        Toolbar.MouseLeftButtonDown += (_, _) => DragMove();
        UndoButton.Click += (_, _) => Undo();
        ResetButton.Click += (_, _) => theme.Replace(ThemePresets.Apply(ThemePresets.Get(theme.Theme.Style)[0], theme.Theme));
        PreviewKeyDown += OnKeyDown;
        theme.Changed += OnThemeChanged;
        theme.Replaced += ShowSection;
        dockItems.Changed += UpdateButtons;
        Closed += (_, _) => theme.Flush();
    }

    private bool IsShowingApps => ReferenceEquals(SectionsList.SelectedItem, AppsSection);

    internal void ShowPage(SettingsPage page) => SectionsList.SelectedItem = page switch
    {
        SettingsPage.Apps => AppsSection,
        SettingsPage.Headers => SettingsCatalog.Headers,
        SettingsPage.Desktop => SettingsCatalog.Desktop,
        _ => SettingsCatalog.Sections[0]
    };

    private void ShowSection()
    {
        if (SectionsList.SelectedItem is not SettingsSection section) return;
        PageTitle.Text = section.Title;
        PageHost.Content = IsShowingApps
            ? new DockAppsView(dockItems, icons, loader, () => theme.Theme)
            : new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = new ThemeSectionView(section, theme, section == SettingsCatalog.Sections[0])
            };
        UpdateButtons();
    }

    private void Undo()
    {
        if (IsShowingApps) dockItems.Undo();
        else theme.Undo();
    }

    private void OnThemeChanged()
    {
        if (!WindowLook.IsSame(shown, theme.Theme))
        {
            shown = theme.Theme;
            ApplyLook();
        }
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        UndoButton.IsEnabled = IsShowingApps ? dockItems.CanUndo : theme.CanUndo;
        ResetButton.Visibility = IsShowingApps ? Visibility.Collapsed : Visibility.Visible;
    }

    private void ApplyLook()
    {
        WindowLook.Apply(this, shown);
        buttons.Apply(shown);
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        var isUndo = arguments.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control;
        if (!isUndo || Keyboard.FocusedElement is TextBox) return;
        Undo();
        arguments.Handled = true;
    }
}
