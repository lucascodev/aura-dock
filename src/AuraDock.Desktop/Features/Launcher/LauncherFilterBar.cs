using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Domain.Launcher;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Desktop.Features.Launcher;

internal sealed class LauncherFilterBar : DockPanel
{
    private static readonly (LauncherSort Sort, string Text)[] Sorts =
        [(LauncherSort.Name, "Nome"), (LauncherSort.MostUsed, "Mais usados"), (LauncherSort.Recent, "Recentes")];

    private readonly LauncherLibrary library;
    private readonly WrapPanel filters = new();
    private readonly StackPanel sorting = new() { Orientation = Orientation.Horizontal };

    public LauncherFilterBar(LauncherLibrary library)
    {
        this.library = library;
        Margin = new Thickness(0, 0, 0, 10);
        SetDock(sorting, System.Windows.Controls.Dock.Right);
        Children.Add(sorting);
        Children.Add(filters);
        Render();
    }

    public event Action? Changed;

    public LauncherFilter Filter { get; private set; } = LauncherFilter.All;

    private void Render()
    {
        filters.Children.Clear();
        AddFilter("Todos", LauncherFilter.All);
        foreach (var category in library.GetCategories()) AddFilter(GetName(category), new LauncherFilter(LauncherFilterKind.Category, category));
        AddFilter("Ocultos", new LauncherFilter(LauncherFilterKind.Hidden));

        sorting.Children.Clear();
        sorting.Children.Add(new TextBlock { Text = "Ordenar", Opacity = 0.7, Margin = new Thickness(12, 5, 8, 0) });
        foreach (var (sort, text) in Sorts)
        {
            sorting.Children.Add(PillButton.Create(text, () => Update(() => library.SetSort(sort)), library.Sort == sort));
        }
    }

    private void AddFilter(string text, LauncherFilter filter) =>
        filters.Children.Add(PillButton.Create(text, () => Update(() => Filter = filter), Filter == filter));

    private void Update(Action change)
    {
        change();
        Render();
        Changed?.Invoke();
    }

    private static string GetName(AppCategory category) => category switch
    {
        AppCategory.Development => "Desenvolvimento",
        AppCategory.Creation => "Criação",
        AppCategory.Office => "Escritório",
        AppCategory.Internet => "Internet",
        AppCategory.Games => "Jogos",
        AppCategory.System => "Sistema",
        AppCategory.Documentation => "Documentação",
        _ => "Outros"
    };
}
