using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Launcher;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Desktop.Features.Launcher;

internal sealed class LauncherFilterBar : DockPanel
{
    private static readonly (LauncherSort Sort, string Text)[] Sorts =
        [(LauncherSort.Name, T("Name")), (LauncherSort.MostUsed, T("Most used")), (LauncherSort.Recent, T("Recent"))];

    public const double SidebarWidth = 184;
    private const double RowRadius = 5;

    private readonly LauncherLibrary library;
    private readonly PopupBrushes brushes;
    private readonly bool isSidebar;
    private readonly bool isNarrow;
    private readonly Panel filters;
    private readonly StackPanel sorting = new() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };

    public LauncherFilterBar(LauncherLibrary library, PopupBrushes brushes, LauncherLayout layout)
    {
        this.library = library;
        this.brushes = brushes;
        isSidebar = layout == LauncherLayout.Menu;
        isNarrow = layout != LauncherLayout.FullScreen;
        filters = isSidebar ? new StackPanel() : new WrapPanel();
        Margin = isSidebar ? new Thickness(0, 0, 12, 0) : new Thickness(0, 0, 0, 10);
        if (isSidebar) Width = SidebarWidth - Margin.Right;
        SetDock(sorting, isSidebar ? System.Windows.Controls.Dock.Bottom : System.Windows.Controls.Dock.Right);
        Children.Add(sorting);
        Children.Add(filters);
        Render();
    }

    public event Action? Changed;

    public LauncherFilter Filter { get; private set; } = LauncherFilter.All;

    private void Render()
    {
        filters.Children.Clear();
        AddFilter(T("All"), LauncherFilter.All);
        foreach (var category in library.GetCategories()) AddFilter(GetName(category), new LauncherFilter(LauncherFilterKind.Category, category));
        AddFilter(T("Hidden"), new LauncherFilter(LauncherFilterKind.Hidden));

        sorting.Children.Clear();
        if (isNarrow)
        {
            AddNextSort();
            return;
        }
        sorting.Children.Add(new TextBlock { Text = T("Sort"), Opacity = 0.7, Margin = new Thickness(12, 5, 8, 0) });
        foreach (var (sort, text) in Sorts)
        {
            sorting.Children.Add(PillButton.Create(text, () => Update(() => library.SetSort(sort)), library.Sort == sort));
        }
    }

    private void AddFilter(string text, LauncherFilter filter)
    {
        void Choose() => Update(() => Filter = filter);
        filters.Children.Add(isSidebar ? CreateRow(text, Choose, Filter == filter) : PillButton.Create(text, Choose, Filter == filter));
    }

    // There is no room for three buttons, so each click goes to the next order.
    private void AddNextSort()
    {
        var current = Array.FindIndex(Sorts, option => option.Sort == library.Sort);
        var text = T($"Sort: {Sorts[current].Text}");
        void Choose() => Update(() => library.SetSort(Sorts[(current + 1) % Sorts.Length].Sort));
        sorting.Children.Add(isSidebar ? CreateRow(text, Choose, false) : PillButton.Create(text, Choose));
    }

    private HoverButton CreateRow(string text, Action choose, bool isSelected)
    {
        var label = new TextBlock { Text = text, Margin = new Thickness(10, 7, 10, 7), TextTrimming = TextTrimming.CharacterEllipsis };
        if (isSelected) label.Foreground = Brushes.White;
        return new HoverButton(label, isSelected ? brushes.Accent : Brushes.Transparent, isSelected ? brushes.Accent : brushes.FillHover, RowRadius, choose) { Width = Width };
    }

    private void Update(Action change)
    {
        change();
        Render();
        Changed?.Invoke();
    }

    private static string GetName(AppCategory category) => category switch
    {
        AppCategory.Development => T("Development"),
        AppCategory.Creation => T("Creation"),
        AppCategory.Office => T("Office"),
        AppCategory.Internet => "Internet",
        AppCategory.Games => T("Games"),
        AppCategory.System => T("System"),
        AppCategory.Documentation => T("Documentation"),
        _ => T("Others")
    };
}
