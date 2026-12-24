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

        AddField("Nome", item.Name, text => Update(index, current => current with { Name = text }, "name"));
        if (item.Kind != DockEntryKind.App) return;
        AddField("Processo", item.Process, text => Update(index, current => current with { Process = text }, "process"));
        Children.Add(new TextBlock
        {
            Text = "O processo acende o ponto e traz a janela para a frente. Se o ponto não aparecer, copie o nome da aba Detalhes do Gerenciador de Tarefas, sem o .exe.",
            FontSize = 12,
            Opacity = 0.65,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 6, 0, 0)
        });
    }

    private void AddField(string label, string value, Action<string> change)
    {
        var input = new TextBox { Text = value, Style = (Style)Application.Current.FindResource("Field") }.WithPlaceholder(label == "Processo" ? "Exemplo: chrome" : "Nome no dock");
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
