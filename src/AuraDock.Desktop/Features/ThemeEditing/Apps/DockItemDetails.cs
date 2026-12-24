using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Domain.Docking;

namespace AuraDock.Desktop.Features.ThemeEditing.Apps;

internal sealed class DockItemDetails : StackPanel
{
    private readonly DockItemsEditor editor;

    public DockItemDetails(DockItemsEditor editor)
    {
        this.editor = editor;
        Margin = new Thickness(0, 12, 0, 0);
    }

    public void Show(int index)
    {
        Children.Clear();
        if (index < 0 || index >= editor.Items.Count) return;
        var item = editor.Items[index];
        if (item.Kind == DockEntryKind.Separator) return;

        AddField(T("Name"), item.Name, T("Name in the dock"), text => Update(index, current => current with { Name = text }, "name"));
        if (item.Kind != DockEntryKind.App) return;
        AddField(T("Process"), item.Process, T("Example: chrome"), text => Update(index, current => current with { Process = text }, "process"));
        Children.Add(new TextBlock
        {
            Text = T("The process lights the dot and brings the window to the front. If the dot does not appear, copy the name from the Details tab of Task Manager, without the .exe."),
            FontSize = 12,
            Opacity = 0.65,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 6, 0, 0)
        });
    }

    private void AddField(string label, string value, string hint, Action<string> change)
    {
        var input = new TextBox { Text = value, Style = (Style)Application.Current.FindResource("Field") }.WithPlaceholder(hint);
        input.LostKeyboardFocus += (_, _) =>
        {
            if (input.Text != value) change(input.Text.Trim());
        };
        var row = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        row.Children.Add(new TextBlock { Text = label, Width = 80, VerticalAlignment = VerticalAlignment.Center });
        row.Children.Add(input);
        Children.Add(row);
    }

    private void Update(int index, Func<DockItemDefinition, DockItemDefinition> change, string field)
    {
        if (index < editor.Items.Count) editor.Replace(index, change(editor.Items[index]), (index, field));
    }
}
