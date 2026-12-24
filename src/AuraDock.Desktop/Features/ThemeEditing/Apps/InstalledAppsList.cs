using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Desktop.Features.ThemeEditing.Apps;

internal sealed class InstalledAppsList : DockPanel
{
    private readonly DockItemsEditor editor;
    private readonly IconLoader icons;
    private readonly AppearanceTheme appearance = new() { IconStyle = IconStyle.Original };
    private readonly StackPanel rows = new();
    private readonly TextBox search = new TextBox { Margin = new Thickness(0, 0, 0, 8) }.WithPlaceholder(T("Search installed apps"));

    public InstalledAppsList(DockItemsEditor editor, IconLoader icons)
    {
        this.editor = editor;
        this.icons = icons;
        search.Style = (Style)Application.Current.FindResource("Field");
        search.TextChanged += (_, _) => Render();
        SetDock(search, System.Windows.Controls.Dock.Top);
        Children.Add(search);
        Children.Add(new ScrollViewer { Content = rows, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        Render();
    }

    private void Render()
    {
        rows.Children.Clear();
        foreach (var app in editor.FindInstalled(search.Text)) rows.Children.Add(CreateRow(app));
    }

    private FrameworkElement CreateRow(InstalledApp app)
    {
        var icon = new Image();
        icons.Load(app.Target, appearance, artwork => icon.Source = artwork.Scaled.Get(icon.Width * VisualTreeHelper.GetDpi(icon).DpiScaleX));
        var row = DockItemRow.Create(app.Name, icon, DockItemRow.CreateAction("\uE710", T($"Add {app.Name} to the dock"), () => editor.AddInstalled(app)));
        row.Margin = new Thickness(6, 4, 10, 4);
        return row;
    }
}
