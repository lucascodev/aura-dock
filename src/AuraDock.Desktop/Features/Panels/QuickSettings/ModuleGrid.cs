using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Panels.QuickSettings;

// Four columns of loose pieces of glass, each one with a control.
internal sealed class ModuleGrid : Grid
{
    public const int Columns = 4;
    public const double Unit = 62;
    public const double Radius = Unit / 2;
    public const double TotalWidth = Columns * (Unit + Gap);
    private const double Gap = 10;

    private readonly ShellTheme theme;

    public ModuleGrid(ShellTheme theme)
    {
        this.theme = theme;
        for (var column = 0; column < Columns; column++) ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Unit + Gap) });
    }

    public static PopupSurface CreateModule(UIElement control, ShellTheme theme) =>
        new(control, theme, 0, Radius) { Margin = new Thickness(Gap / 2) };

    public void Add(UIElement control, int row, int column, int columns = 1, int rows = 1)
    {
        while (RowDefinitions.Count < row + rows) RowDefinitions.Add(new RowDefinition { Height = new GridLength(Unit + Gap) });
        var module = CreateModule(control, theme);
        SetRow(module, row);
        SetColumn(module, column);
        SetColumnSpan(module, columns);
        SetRowSpan(module, rows);
        Children.Add(module);
    }
}
