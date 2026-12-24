using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Desktop.Features.Launcher;

internal sealed class LauncherView : DockPanel
{
    private readonly LauncherLibrary library;
    private readonly ShellTheme theme;
    private readonly IconLoader icons;
    private readonly LauncherActions actions;
    private readonly PopupBrushes brushes;
    private readonly LauncherFilterBar filterBar;
    private readonly StackPanel content = new();
    private readonly ScrollViewer scroller = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Focusable = false };
    private readonly List<(InstalledApp App, HoverButton Tile)> results = [];
    private string query = "";
    private int selected = -1;

    public LauncherView(LauncherLibrary library, ShellTheme theme, IconLoader icons, LauncherActions actions, SearchBox? externalSearch = null)
    {
        this.library = library;
        this.theme = theme;
        this.icons = icons;
        this.actions = actions;
        brushes = new PopupBrushes(theme);
        filterBar = new LauncherFilterBar(library, brushes, theme.Launcher.Layout);
        filterBar.Changed += Render;
        scroller.Content = content;

        if (externalSearch is not null) Follow(externalSearch);
        else if (theme.Launcher.ShowSearch) AddSearch();
        if (theme.Launcher.ShowPower && IsMenu) AddPower();
        if (IsMenu) AddSide(filterBar);
        else if (theme.Launcher.Layout != LauncherLayout.List) AddTop(filterBar);
        if (theme.Launcher.ShowPower && !IsMenu) AddPower();
        Children.Add(scroller);
        PreviewKeyDown += OnKeyDown;
        Render();
    }

    private bool IsMenu => theme.Launcher.Layout == LauncherLayout.Menu;

    private int Columns => theme.Launcher.Layout == LauncherLayout.List ? 1 : theme.Launcher.Columns;

    private void AddTop(UIElement element)
    {
        SetDock(element, System.Windows.Controls.Dock.Top);
        Children.Add(element);
    }

    private void AddSide(UIElement element)
    {
        SetDock(element, System.Windows.Controls.Dock.Left);
        Children.Add(element);
    }

    private void AddSearch()
    {
        var search = new SearchBox(brushes, T("Search apps"));
        if (theme.Launcher.Layout is LauncherLayout.Panel or LauncherLayout.Menu) search.FillWidth(theme.Menu.CornerRadius);
        Follow(search);
        Loaded += (_, _) => search.FocusInput();
        AddTop(search);
    }

    private void Follow(SearchBox search) => search.QueryChanged += text =>
    {
        query = text;
        Render();
    };

    private void AddPower()
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = IsMenu ? HorizontalAlignment.Right : HorizontalAlignment.Center, Margin = new Thickness(0, IsMenu ? 10 : 16, 0, 0) };
        foreach (var (text, execute) in actions.Power)
        {
            var button = PanelButton.Create(text, brushes, execute);
            button.Margin = new Thickness(4, 0, 4, 0);
            panel.Children.Add(button);
        }
        SetDock(panel, System.Windows.Controls.Dock.Bottom);
        Children.Add(panel);
    }

    private void Render()
    {
        content.Children.Clear();
        results.Clear();
        foreach (var group in library.GetGroups(filterBar.Filter, query, Columns)) AddGroup(group);
        if (results.Count == 0) content.Children.Add(new TextBlock { Text = T("No apps here"), Opacity = 0.7, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 40, 0, 0) });
        filterBar.Visibility = query.Trim().Length > 0 ? Visibility.Collapsed : Visibility.Visible;
        scroller.ScrollToTop();
        Select(query.Trim().Length > 0 && results.Count > 0 ? 0 : -1);
    }

    private void AddGroup(LauncherGroup group)
    {
        if (group.Apps.Count == 0) return;
        if (group.Title.Length > 0) content.Children.Add(new TextBlock { Text = group.Title, FontWeight = FontWeights.SemiBold, FontSize = 15, Margin = new Thickness(8, 10, 0, 6) });
        var grid = new UniformGrid { Columns = Columns };
        foreach (var app in group.Apps)
        {
            var tile = LauncherTile.Create(app, theme, brushes, icons, () => actions.Open(app));
            tile.MouseRightButtonUp += (_, arguments) =>
            {
                arguments.Handled = true;
                GlassContextMenu.Show(tile, GetMenu(app), theme);
            };
            results.Add((app, tile));
            grid.Children.Add(tile);
        }
        content.Children.Add(grid);
    }

    private IEnumerable<MenuEntry> GetMenu(InstalledApp app)
    {
        yield return new MenuEntry(T("Open"), () => actions.Open(app));
        var isOwn = OwnApps.Find(app.Target) is not null;
        if (!isOwn) yield return new MenuEntry(T("Open as administrator"), () => actions.OpenAsAdministrator(app));
        yield return MenuEntry.Separator;
        if (actions.CanPin(app)) yield return new MenuEntry(T("Add to dock"), () => actions.PinToDock(app));
        yield return new MenuEntry(library.IsFavorite(app) ? T("Remove from favorites") : T("Add to favorites"), () => Change(() => library.ToggleFavorite(app)));
        yield return new MenuEntry(library.IsHidden(app) ? T("Show in the start menu") : T("Hide from the start menu"), () => Change(() => library.ToggleHidden(app)));
        if (isOwn) yield break;
        yield return MenuEntry.Separator;
        yield return new MenuEntry(T("Uninstall…"), actions.OpenUninstall);
    }

    private void Change(Action change)
    {
        var offset = scroller.VerticalOffset;
        change();
        Render();
        scroller.ScrollToVerticalOffset(offset);
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments) => HandleKey(arguments);

    // The search box may live outside this view.
    public void HandleKey(KeyEventArgs arguments)
    {
        switch (arguments.Key)
        {
            case Key.Down: Select(selected < 0 ? 0 : selected + Columns); break;
            case Key.Up: Select(selected - Columns); break;
            case Key.Right when selected >= 0: Select(selected + 1); break;
            case Key.Left when selected > 0: Select(selected - 1); break;
            case Key.Enter when selected >= 0: actions.Open(results[selected].App); break;
            default: return;
        }
        arguments.Handled = true;
    }

    private void Select(int index)
    {
        if (selected >= 0 && selected < results.Count) results[selected].Tile.SetHighlighted(false);
        selected = results.Count == 0 || index < 0 ? -1 : Math.Min(index, results.Count - 1);
        if (selected < 0) return;
        results[selected].Tile.SetHighlighted(true);
        results[selected].Tile.BringIntoView();
    }
}
