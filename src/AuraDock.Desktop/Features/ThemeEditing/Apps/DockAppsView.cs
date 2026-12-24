using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Docking;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Apps;

internal sealed class DockAppsView : Grid
{
    private readonly DockItemsEditor editor;
    private readonly DockItemsList items;
    private readonly DockItemDetails details;
    private readonly WrapPanel extras = new() { Margin = new Thickness(0, 10, 0, 0) };

    public DockAppsView(DockItemsEditor editor, DockIconFactory icons, IconLoader loader, Func<ShellTheme> getTheme)
    {
        this.editor = editor;
        items = new DockItemsList(editor, icons, getTheme);
        details = new DockItemDetails(editor);
        Margin = new Thickness(20, 12, 20, 16);
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var installed = CreateColumn(T("Installed apps"), new InstalledAppsList(editor, loader));
        installed.Margin = new Thickness(24, 0, 0, 0);
        SetColumn(installed, 1);
        Children.Add(CreateColumn(T("In the dock: drag to change the order. Saved automatically."), items, details, extras));
        Children.Add(installed);

        items.SelectionChanged += (_, _) => details.Show(items.SelectedIndex);
        Loaded += (_, _) => editor.Changed += Render;
        Unloaded += (_, _) => editor.Changed -= Render;
        RenderExtras();
    }

    private static DockPanel CreateColumn(string title, UIElement main, params UIElement[] bottom)
    {
        var column = new DockPanel();
        var heading = new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 8) };
        DockPanel.SetDock(heading, System.Windows.Controls.Dock.Top);
        column.Children.Add(heading);
        foreach (var element in bottom.Reverse())
        {
            DockPanel.SetDock(element, System.Windows.Controls.Dock.Bottom);
            column.Children.Add(element);
        }
        column.Children.Add(main);
        return column;
    }

    private void Render()
    {
        items.Render();
        RenderExtras();
    }

    private void RenderExtras()
    {
        extras.Children.Clear();
        extras.Children.Add(PillButton.Create(T("Program (.exe)…"), ChooseExecutable));
        extras.Children.Add(PillButton.Create(T("Separator"), editor.AddSeparator));
        AddSpecial(DockEntryKind.StartMenu, "Apps");
        AddSpecial(DockEntryKind.Files, T("Files"));
        AddSpecial(DockEntryKind.Terminal, "Terminal");
        AddSpecial(DockEntryKind.Settings, T("Settings"));
        AddSpecial(DockEntryKind.RecycleBin, T("Trash"));
    }

    private void AddSpecial(DockEntryKind kind, string name)
    {
        if (!editor.Contains(kind)) extras.Children.Add(PillButton.Create(name, () => editor.AddSpecial(kind, name)));
    }

    private void ChooseExecutable()
    {
        if (FilePicker.ChooseProgram(Window.GetWindow(this), T("Choose program")) is { } program) editor.AddExecutable(program);
    }
}
