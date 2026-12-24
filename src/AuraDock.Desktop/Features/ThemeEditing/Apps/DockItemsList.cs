using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AuraDock.Desktop.Features.Docking;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Apps;

internal sealed class DockItemsList : ListBox
{
    private readonly DockItemsEditor editor;
    private readonly DockIconFactory icons;
    private readonly Func<ShellTheme> getTheme;
    private const double DraggedOpacity = 0.55;

    private double? pressedAt;
    private int startIndex = -1;
    private int dragIndex = -1;

    public DockItemsList(DockItemsEditor editor, DockIconFactory icons, Func<ShellTheme> getTheme)
    {
        this.editor = editor;
        this.icons = icons;
        this.getTheme = getTheme;
        Background = System.Windows.Media.Brushes.Transparent;
        BorderThickness = new Thickness(0);
        // Rows created here take the text color from the list, which is black unless the theme says otherwise.
        SetResourceReference(ForegroundProperty, "Ink");
        ItemContainerStyle = (Style)Application.Current.FindResource("RowContainer");
        ScrollViewer.SetHorizontalScrollBarVisibility(this, ScrollBarVisibility.Disabled);
        PreviewMouseLeftButtonDown += OnPressed;
        PreviewMouseMove += OnMoved;
        PreviewMouseLeftButtonUp += OnReleased;
        LostMouseCapture += (_, _) => CancelDrag();
        PreviewKeyDown += OnKeyDown;
        Render();
    }

    public void Render()
    {
        var selected = SelectedIndex;
        Items.Clear();
        for (var i = 0; i < editor.Items.Count; i++) Items.Add(CreateRow(editor.Items[i], i));
        SelectedIndex = Math.Min(selected, Items.Count - 1);
    }

    public void MoveItem(int from, int to)
    {
        editor.Move(from, to);
        SelectedIndex = Math.Clamp(to, 0, Items.Count - 1);
    }

    private FrameworkElement CreateRow(DockItemDefinition item, int index)
    {
        var entry = editor.Resolve(item);
        var isMissing = entry is null;
        var text = item.Kind == DockEntryKind.Separator ? "Separador" : isMissing ? $"{item.Name} (não encontrado)" : item.Name;
        return DockItemRow.Create(
            text,
            DockItemRow.CreateIcon(item, entry, getTheme(), icons),
            DockItemRow.CreateAction("\uE70E", "Mover para cima", () => MoveItem(index, index - 1)),
            DockItemRow.CreateAction("\uE70D", "Mover para baixo", () => MoveItem(index, index + 1)),
            DockItemRow.CreateAction("\uE711", "Remover do dock", () => editor.RemoveAt(index)));
    }

    private bool IsDragging => dragIndex >= 0;

    private void OnPressed(object sender, MouseButtonEventArgs arguments)
    {
        pressedAt = null;
        if (arguments.OriginalSource is not DependencyObject source || FindParent<Button>(source) is not null) return;
        if (FindParent<ListBoxItem>(source) is not { } container) return;
        startIndex = ItemContainerGenerator.IndexFromContainer(container);
        pressedAt = arguments.GetPosition(this).Y;
    }

    // The row follows the mouse through the list, and the dock only changes when it is dropped.
    private void OnMoved(object sender, MouseEventArgs arguments)
    {
        if (pressedAt is not { } start || arguments.LeftButton != MouseButtonState.Pressed) return;
        var position = arguments.GetPosition(this).Y;
        if (!IsDragging)
        {
            if (Math.Abs(position - start) < SystemParameters.MinimumVerticalDragDistance * 2) return;
            // The list takes the mouse when a row is pressed, and would select every row that the mouse crosses.
            dragIndex = startIndex;
            Mouse.Capture(this, CaptureMode.Element);
            Cursor = Cursors.SizeNS;
            ShowDragged();
        }
        arguments.Handled = true;
        var target = FindIndex(position);
        if (target == dragIndex) return;
        var row = Items[dragIndex];
        Items.RemoveAt(dragIndex);
        Items.Insert(target, row);
        dragIndex = target;
        ShowDragged();
    }

    private void OnReleased(object sender, MouseButtonEventArgs arguments)
    {
        pressedAt = null;
        if (!IsDragging) return;
        arguments.Handled = true;
        var (from, to) = (startIndex, dragIndex);
        EndDrag();
        if (from == to) Render();
        else MoveItem(from, to);
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key != Key.Escape || !IsDragging) return;
        arguments.Handled = true;
        CancelDrag();
    }

    private void CancelDrag()
    {
        pressedAt = null;
        if (!IsDragging) return;
        EndDrag();
        Render();
    }

    private void EndDrag()
    {
        dragIndex = -1;
        Cursor = null;
        if (IsMouseCaptured) ReleaseMouseCapture();
    }

    private void ShowDragged()
    {
        SelectedIndex = dragIndex;
        foreach (FrameworkElement row in Items) row.Opacity = row == Items[dragIndex] ? DraggedOpacity : 1;
        ScrollIntoView(Items[dragIndex]);
    }

    // Above the first visible row or below the last one, the list moves one row at a time.
    private int FindIndex(double position)
    {
        if (position < 0) return Math.Max(0, dragIndex - 1);
        if (position > ActualHeight) return Math.Min(Items.Count - 1, dragIndex + 1);
        for (var i = 0; i < Items.Count; i++)
        {
            if (ItemContainerGenerator.ContainerFromIndex(i) is not FrameworkElement container) continue;
            var top = container.TranslatePoint(new Point(), this).Y;
            if (position >= top && position < top + container.ActualHeight) return i;
        }
        return dragIndex;
    }

    private static T? FindParent<T>(DependencyObject? element) where T : DependencyObject
    {
        while (element is not null and not T)
        {
            element = element is System.Windows.Media.Visual ? System.Windows.Media.VisualTreeHelper.GetParent(element) : LogicalTreeHelper.GetParent(element);
        }
        return element as T;
    }
}
