using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

// What one tab shows: a folder, or two of them side by side. The commands act on the side in use.
internal sealed class FolderPanes : Grid
{
    private const double SmallestSide = 150;
    private const double SplitterWidth = 6;

    private readonly Func<string?, Func<FilesViewModel?>, FolderView> create;
    private readonly List<FolderView> views = [];

    public FolderPanes(Func<string?, Func<FilesViewModel?>, FolderView> create, string? start)
    {
        this.create = create;
        Active = Add(start);
        Arrange();
    }

    // The folder of a side, or which side is in use.
    public event Action? Changed;
    public event Action? SelectionChanged;

    public IReadOnlyList<FolderView> Views => views;
    public FolderView Active { get; private set; }
    public bool IsSplit => views.Count > 1;

    public void ToggleSplit()
    {
        if (IsSplit) CloseSide(Active);
        else Split(Active.ViewModel.CurrentPath, Active.Layout);
    }

    // A tab that was closed, as it was.
    public void Restore(ClosedTab closed)
    {
        Active.SetLayout(closed.Sides[0].Layout);
        foreach (var side in closed.Sides.Skip(1)) Split(side.Path, side.Layout);
        Activate(views[closed.Active]);
    }

    public void FocusOther()
    {
        if (FindOther(Active) is not { } other) return;
        Activate(other);
        other.FocusItems();
    }

    public void RefreshIfFast()
    {
        foreach (var view in views) view.ViewModel.RefreshIfFast();
    }

    public void Close()
    {
        foreach (var view in views) view.ViewModel.Close();
    }

    private void Split(string path, FolderLayout layout)
    {
        var view = Add(path);
        view.SetLayout(layout);
        Arrange();
        Activate(view);
    }

    private void CloseSide(FolderView view)
    {
        if (FindOther(view) is not { } other) return;
        views.Remove(view);
        view.ViewModel.Close();
        Arrange();
        Activate(other);
        other.FocusItems();
    }

    private FolderView Add(string? path)
    {
        FolderView view = null!;
        view = create(path, () => FindOther(view)?.ViewModel);
        views.Add(view);
        view.ViewModel.PropertyChanged += (_, _) => Notify(view);
        view.SelectionChanged += () =>
        {
            if (view == Active) SelectionChanged?.Invoke();
        };
        view.PreviewMouseDown += (_, _) => Activate(view);
        view.GotKeyboardFocus += (_, _) => Activate(view);
        view.CloseRequested += () => CloseSide(view);
        return view;
    }

    private void Activate(FolderView view)
    {
        if (!views.Contains(view)) return;
        var isNew = view != Active;
        Active = view;
        foreach (var side in views) side.ShowSide(IsSplit, side == view);
        if (isNew) Changed?.Invoke();
    }

    // A closed side may still finish reading its folder.
    private void Notify(FolderView view)
    {
        if (views.Contains(view)) Changed?.Invoke();
    }

    private FolderView? FindOther(FolderView view) => views.FirstOrDefault(other => other != view);

    private void Arrange()
    {
        Children.Clear();
        ColumnDefinitions.Clear();
        foreach (var view in views)
        {
            if (ColumnDefinitions.Count > 0) AddSplitter();
            ColumnDefinitions.Add(new ColumnDefinition { MinWidth = SmallestSide });
            SetColumn(view, ColumnDefinitions.Count - 1);
            Children.Add(view);
        }
    }

    private void AddSplitter()
    {
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var line = new Border { Width = 1, HorizontalAlignment = HorizontalAlignment.Center };
        line.SetResourceReference(Border.BackgroundProperty, "Divider");
        var splitter = new GridSplitter { Width = SplitterWidth, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Stretch, ResizeBehavior = GridResizeBehavior.PreviousAndNext, Background = Brushes.Transparent, Focusable = false };
        foreach (var element in new UIElement[] { line, splitter })
        {
            SetColumn(element, ColumnDefinitions.Count - 1);
            Children.Add(element);
        }
    }
}
