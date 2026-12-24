using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Animations;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Features.Windowing.Previews;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Windowing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Shell;

namespace AuraDock.Desktop.Features.Docking;

public partial class DockWindow : Window
{
    private const double RestingDurationMs = 150;
    private const double LabelGap = 10;
    private const double SensorThickness = 3;
    private const double SidePadding = 8;
    private const double PanelPadding = 2;

    private static readonly TimeSpan SlideTime = TimeSpan.FromMilliseconds(240);

    private readonly List<DockItemView> items = [];
    private readonly SizeAnimator sizes;
    private readonly WheelSteps wheel = new();
    private readonly DispatcherTimer hideTimer = new() { Interval = TimeSpan.FromMilliseconds(450) };
    private IReadOnlyList<double> restingCenters = [];
    private IReadOnlyList<DockEntry> shownEntries = [];
    private DockItemView? hoveredItem;
    private ShellTheme theme = new();
    private bool isHeld;

    public DockWindow()
    {
        InitializeComponent();
        sizes = new SizeAnimator((index, size) => items[index].SetSize(size));
        sizes.FrameApplied += PlaceLabel;
        hideTimer.Tick += (_, _) => HideShelf();
        MouseMove += OnMouseMove;
        MouseLeave += OnMouseLeave;
        MouseEnter += (_, _) => ShowShelf();
        MouseRightButtonUp += (_, _) => MenuRequested?.Invoke(hoveredItem?.Entry, hoveredItem?.Icon ?? Shelf);
    }

    public event Action<DockEntry>? EntryClicked;
    public event Action<DockEntry>? EntryMiddleClicked;
    public event Action<DockEntry, int>? EntryScrolled;
    public event Action<DockEntry?, FrameworkElement>? MenuRequested;

    private double ItemsStart => theme.HasPanel ? PanelPadding : SidePadding;

    // The bar of the panel hides and appears with the dock.
    internal event Action<double, TimeSpan>? ShelfMoved;

    private bool IsHorizontal => theme.Dock.Position == DockPosition.Bottom;

    internal void Apply(ShellTheme newTheme, IReadOnlyList<DockEntry> entries, DockIconFactory icons)
    {
        theme = newTheme;
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        RestorePosition();
        ArrangeShelf();
        BuildItems(entries, icons);
        hideTimer.Stop();
        ShelfOffset.BeginAnimation(TranslateTransform.XProperty, null);
        ShelfOffset.BeginAnimation(TranslateTransform.YProperty, null);
        EdgeSensor.Visibility = theme.Dock.AutoHide ? Visibility.Visible : Visibility.Collapsed;
        ShelfMoved?.Invoke(0, TimeSpan.Zero);
        if (theme.Dock.AutoHide) hideTimer.Start();
    }

    // Changes only where the panel is, and keeps the icons and what is moving.
    internal void Fit(ShellTheme fitted)
    {
        theme = fitted;
        RestorePosition();
        ArrangeShelf();
        restingCenters = GetCenters(shownEntries);
    }

    internal void SetEntries(IReadOnlyList<DockEntry> entries, DockIconFactory icons) 
    {
        BuildItems(entries, icons);
        UpdateLayout();
    }

    internal void ShowPreview(nint window, ScaledImage? preview)
    {
        var item = items.FirstOrDefault(candidate => candidate.Entry.Window == window);
        (item?.Icon as MinimizedWindowIcon)?.Show(preview);
    }

    internal void SetGlass(Brush? brush) => Glass.Background = brush ?? ThemeColors.ToBrush("#2A2A32", 0.8);

    internal void Update(ShellSnapshot snapshot)
    {
        foreach (var item in items) item.SetState(
            snapshot.OpenProcesses.Contains(item.Entry.ProcessName),
            snapshot.ActiveWindow is { IsMinimized: false } active && item.Entry.BelongsTo(active.ProcessName));
    }

    internal FrameworkElement GetIcon(DockEntry entry) => items.FirstOrDefault(candidate => candidate.Entry == entry)?.Icon ?? Shelf;

    internal void PlayLaunch(DockEntry entry)
    {
        var item = items.FirstOrDefault(candidate => candidate.Entry == entry);
        if (item is not null) LaunchAnimator.Play(item, theme.Animation, theme.Dock.Position);
    }

    // A window goes to its own place, or to the icon of its app. Apps outside the dock shrink into its center.
    internal Rect GetIconBounds(AppWindow window)
    {
        var item = items.FirstOrDefault(candidate => candidate.Entry.Window == window.Handle)
            ?? items.FirstOrDefault(candidate => candidate.Entry.BelongsTo(window.ProcessName));
        var anchor = item?.Icon ?? (theme.FillsEdge ? ItemsHost : Shelf);
        var origin = anchor.TranslatePoint(new Point(), this);
        var bounds = new Rect(Left + origin.X, Top + origin.Y, anchor.ActualWidth, anchor.ActualHeight);
        if (item is not null) return bounds;
        var size = theme.Dock.IconSize;
        return new Rect(bounds.X + ((bounds.Width - size) / 2), bounds.Y + ((bounds.Height - size) / 2), size, size);
    }

    internal void RestorePosition()
    {
        var bounds = DockPlacement.GetWindowBounds(theme);
        if (Width != bounds.Width) Width = bounds.Width;
        if (Height != bounds.Height) Height = bounds.Height;
        if (Left != bounds.Left) Left = bounds.Left;
        if (Top != bounds.Top) Top = bounds.Top;
    }

    private void ArrangeShelf()
    {
        var dock = theme.Dock;
        var appearance = theme.Appearance;
        var (horizontal, vertical) = dock.Position switch
        {
            DockPosition.Left => (HorizontalAlignment.Left, theme.FillsSide ? VerticalAlignment.Stretch : VerticalAlignment.Center),
            DockPosition.Right => (HorizontalAlignment.Right, theme.FillsSide ? VerticalAlignment.Stretch : VerticalAlignment.Center),
            _ => (theme.HasPanel ? HorizontalAlignment.Stretch : HorizontalAlignment.Center, VerticalAlignment.Bottom)
        };

        Shelf.HorizontalAlignment = horizontal;
        Shelf.VerticalAlignment = vertical;
        Shelf.Margin = dock.Position switch
        {
            DockPosition.Left => new Thickness(dock.EdgeDistance, 0, 0, 0),
            DockPosition.Right => new Thickness(0, 0, dock.EdgeDistance, 0),
            _ => theme.HasPanel ? new Thickness(dock.EdgeDistance, 0, dock.EdgeDistance, dock.EdgeDistance) : new Thickness(0, 0, 0, dock.EdgeDistance)
        };

        foreach (var layer in new[] { Glass, Tint })
        {
            layer.CornerRadius = new CornerRadius(dock.CornerRadius);
            layer.HorizontalAlignment = IsHorizontal ? HorizontalAlignment.Stretch : horizontal;
            layer.VerticalAlignment = IsHorizontal ? VerticalAlignment.Bottom : VerticalAlignment.Stretch;
            layer.Width = IsHorizontal ? double.NaN : dock.Thickness;
            layer.Height = IsHorizontal ? dock.Thickness : double.NaN;
        }
        Glass.Effect = appearance.ShadowOpacity > 0 && !theme.FillsSide
            ? new DropShadowEffect { BlurRadius = 14, ShadowDepth = 2, Direction = 270, Opacity = appearance.ShadowOpacity }
            : null;
        Tint.Background = ThemeColors.ToBrush(dock.TintColor, dock.TintOpacity);
        Tint.BorderBrush = ThemeColors.ToBrush(appearance.BorderColor, appearance.BorderOpacity);
        Tint.BorderThickness = new Thickness(theme.FillsSide ? 0 : appearance.BorderThickness);

        ItemsHost.Orientation = IsHorizontal ? Orientation.Horizontal : Orientation.Vertical;
        ItemsHost.HorizontalAlignment = theme.HasPanel ? HorizontalAlignment.Left : horizontal;
        ItemsHost.VerticalAlignment = theme.FillsSide ? VerticalAlignment.Top : vertical;
        ItemsHost.Margin = dock.Position switch
        {
            DockPosition.Left => new Thickness(3, SidePadding, 0, SidePadding),
            DockPosition.Right => new Thickness(0, SidePadding, 3, SidePadding),
            _ => new Thickness(ItemsStart, 0, ItemsStart, dock.Indicator == IndicatorStyle.Highlight ? 0 : 3)
        };
        EndHost.HorizontalAlignment = horizontal;
        EndHost.Margin = ItemsHost.Margin;

        EdgeSensor.HorizontalAlignment = IsHorizontal ? HorizontalAlignment.Stretch : horizontal;
        EdgeSensor.VerticalAlignment = IsHorizontal ? VerticalAlignment.Bottom : VerticalAlignment.Stretch;
        EdgeSensor.Width = IsHorizontal ? double.NaN : SensorThickness;
        EdgeSensor.Height = IsHorizontal ? SensorThickness : double.NaN;
    }

    private void BuildItems(IReadOnlyList<DockEntry> entries, DockIconFactory icons)
    {
        var knownWindows = items.Select(item => item.Entry.Window).ToHashSet();
        hoveredItem = null;
        Label.Visibility = Visibility.Hidden;
        ItemsHost.Children.Clear();
        EndHost.Children.Clear();
        items.Clear();
        var launcher = theme.FillsSide ? DockLayout.SplitLauncher(entries).Launcher : null;

        foreach (var entry in entries)
        {
            if (entry.IsSeparator)
            {
                ItemsHost.Children.Add(CreateSeparator());
                continue;
            }
            var item = new DockItemView(entry, icons.Create(entry, theme), theme);
            item.MouseLeftButtonUp += (_, _) => EntryClicked?.Invoke(entry);
            item.MouseUp += (_, arguments) =>
            {
                if (arguments.ChangedButton == MouseButton.Middle) EntryMiddleClicked?.Invoke(entry);
            };
            item.MouseWheel += (_, arguments) => Turn(entry, arguments.Delta);
            if (entry.Kind == DockEntryKind.MinimizedWindow && !knownWindows.Contains(entry.Window)) RevealOnLanding(item);
            items.Add(item);
            (ReferenceEquals(entry, launcher) ? EndHost : ItemsHost).Children.Add(item);
        }
        shownEntries = entries;
        restingCenters = GetCenters(entries);
        sizes.Reset(items.Count, theme.Dock.IconSize);
    }

    private void Turn(DockEntry entry, int delta)
    {
        if (wheel.Add(delta) is var steps and not 0) EntryScrolled?.Invoke(entry, steps);
    }

    private IReadOnlyList<double> GetCenters(IReadOnlyList<DockEntry> entries)
    {
        var bounds = DockPlacement.GetWindowBounds(theme);
        if (theme.HasPanel) return DockLayout.GetPanelCenters(entries, theme.Dock, bounds.Width, theme.Dock.EdgeDistance + PanelPadding);
        return theme.FillsSide
            ? DockLayout.GetWholeSideCenters(entries, theme.Dock, bounds.Height, SidePadding)
            : DockLayout.GetRestingCenters(entries, theme.Dock);
    }

    // The place stays empty until the window that is flying to it arrives.
    private void RevealOnLanding(DockItemView item)
    {
        const double fadeMs = 90;
        var delay = theme.Animation.Minimize == MinimizeAnimation.None ? 0 : Math.Max(0, theme.Animation.MinimizeDurationMs - fadeMs);
        var reveal = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(fadeMs)) { BeginTime = TimeSpan.FromMilliseconds(delay), FillBehavior = FillBehavior.HoldEnd };
        item.Opacity = 0;
        item.BeginAnimation(OpacityProperty, reveal);
    }

    private Rectangle CreateSeparator()
    {
        var length = theme.Dock.IconSize - 6;
        return new Rectangle
        {
            Fill = ThemeColors.ToBrush(DockInk.GetColor(theme.Dock), 0.35),
            Width = IsHorizontal ? 1 : length,
            Height = IsHorizontal ? length : 1,
            Margin = theme.Dock.Position switch
            {
                DockPosition.Left => new Thickness(10, 8, 0, 8),
                DockPosition.Right => new Thickness(0, 8, 10, 8),
                _ => new Thickness(8, 0, 8, theme.HasPanel ? (theme.Dock.Thickness - length) / 2 : 10)
            },
            HorizontalAlignment = Shelf.HorizontalAlignment,
            VerticalAlignment = IsHorizontal ? VerticalAlignment.Bottom : VerticalAlignment.Center
        };
    }

    private void OnMouseMove(object sender, MouseEventArgs arguments)
    {
        if (items.Count == 0 || EdgeSensor.IsMouseDirectlyOver) return;
        var pointer = arguments.GetPosition(this);
        var offset = IsHorizontal ? pointer.X - (ActualWidth / 2) : pointer.Y - (ActualHeight / 2);
        var distances = restingCenters.Select(center => Math.Abs(offset - center)).ToArray();

        var nearest = distances.Min();
        // The empty part of a dock that goes from end to end belongs to no app.
        var isOverItem = !theme.FillsEdge || nearest <= (theme.Dock.IconSize / 2) + theme.Dock.IconSpacing;
        hoveredItem = isOverItem ? items[Array.IndexOf(distances, nearest)] : null;
        if (!isOverItem) Label.Visibility = Visibility.Hidden;
        sizes.MoveTo(distances.Select(distance => Magnifier.GetSize(distance, theme.Dock)).ToArray(), theme.Animation.MagnifySmoothingMs);
    }

    private void OnMouseLeave(object sender, MouseEventArgs arguments)
    {
        hoveredItem = null;
        Label.Visibility = Visibility.Hidden;
        sizes.MoveTo(Enumerable.Repeat(theme.Dock.IconSize, items.Count).ToArray(), RestingDurationMs);
        if (theme.Dock.AutoHide) hideTimer.Start();
    }

    private void PlaceLabel()
    {
        if (hoveredItem is null || !theme.Dock.ShowLabels) return;
        LabelText.Text = hoveredItem.Entry.Name;
        Label.Visibility = Visibility.Visible;
        UpdateLayout();

        var icon = hoveredItem.Icon;
        var origin = icon.TranslatePoint(new Point(), Root);
        var (left, top) = theme.Dock.Position switch
        {
            DockPosition.Left => (origin.X + icon.ActualWidth + LabelGap, origin.Y + ((icon.ActualHeight - Label.ActualHeight) / 2)),
            DockPosition.Right => (origin.X - Label.ActualWidth - LabelGap, origin.Y + ((icon.ActualHeight - Label.ActualHeight) / 2)),
            _ => (origin.X + ((icon.ActualWidth - Label.ActualWidth) / 2), origin.Y - Label.ActualHeight - LabelGap)
        };
        Canvas.SetLeft(Label, left);
        Canvas.SetTop(Label, top);
    }

    // The pointer over the bar of the panel counts as being over the dock.
    internal void Hold(bool isOverBar)
    {
        isHeld = isOverBar;
        if (isOverBar) ShowShelf();
        else if (theme.Dock.AutoHide) hideTimer.Start();
    }

    private void ShowShelf()
    {
        hideTimer.Stop();
        if (theme.Dock.AutoHide) SlideShelf(0);
    }

    private void HideShelf()
    {
        hideTimer.Stop();
        if (IsMouseOver || isHeld) return;
        var distance = theme.Dock.Thickness + theme.Dock.EdgeDistance + 20;
        SlideShelf(theme.Dock.Position == DockPosition.Left ? -distance : distance);
    }

    private void SlideShelf(double offset)
    {
        var property = IsHorizontal ? TranslateTransform.YProperty : TranslateTransform.XProperty;
        ShelfOffset.BeginAnimation(property, new DoubleAnimation(offset, SlideTime) { EasingFunction = new QuadraticEase() });
        ShelfMoved?.Invoke(offset, SlideTime);
    }
}
