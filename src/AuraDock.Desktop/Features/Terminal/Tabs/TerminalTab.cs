using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Tabs;

namespace AuraDock.Desktop.Features.Terminal.Tabs;

internal sealed class TerminalTab : TabHeader
{
    private const double TopSpace = 8;

    private readonly TextBlock title = new() { FontSize = 13, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock folder = new() { FontSize = 12, Opacity = 0.6, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 1, 0, 0) };

    public TerminalTab(TerminalPane pane) : base(CreateShape(), T("Close tab (Ctrl+Shift+W)"))
    {
        Pane = pane;
        Margin = new Thickness(0, TopSpace, 0, 0);
        var badge = ShellBadge.Create(pane.Profile);
        badge.Margin = new Thickness(0, 0, 8, 0);
        SetContent(badge, title, folder);
        pane.TitleChanged += UpdateTitle;
        UpdateTitle();
    }

    public TerminalPane Pane { get; }

    private static TabShape CreateShape()
    {
        var shape = new TabShape();
        shape.SetResourceReference(TabShape.FillProperty, "TerminalBack");
        return shape;
    }

    private void UpdateTitle()
    {
        title.Text = Pane.Title;
        folder.Text = Pane.IsBusy ? "" : Pane.FolderName;
        ToolTip = $"{Pane.Title}\n{Pane.Folder}";
    }
}
