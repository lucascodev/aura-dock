using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.DesktopArea.Widgets;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Files;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.DesktopArea;

namespace AuraDock.Desktop.Features.DesktopArea;

public partial class DesktopWindow : Window
{
    private const int PositionChangingMessage = 0x0046;
    private const string InternalFormat = "AuraDock.DesktopEntries";

    private readonly DesktopViewModel viewModel;
    private readonly Action<IReadOnlyList<MenuEntry>, Point> showMenu;
    private readonly INativeDesktop nativeDesktop;
    private readonly FolderCommands commands;
    private readonly DesktopMenu menu;
    private readonly ItemShortcuts shortcuts;
    private readonly WidgetBoard widgets;
    private ShellTheme theme;
    private DesktopEntryViewModel? pressedEntry;
    private Point pressedAt;
    private Point? marqueeStart;
    private bool canClose;

    internal DesktopWindow(DesktopViewModel viewModel, FilesServices services, ShellTheme theme, FilesActions filesActions, DesktopActions actions, WidgetServices widgetServices, INativeDesktop nativeDesktop)
    {
        this.viewModel = viewModel;
        this.theme = theme;
        this.nativeDesktop = nativeDesktop;
        showMenu = filesActions.ShowMenu;
        commands = new FolderCommands(this, viewModel, services, () => this.theme, filesActions);
        menu = new DesktopMenu(viewModel, commands, actions);
        shortcuts = new ItemShortcuts(commands);
        InitializeComponent();
        this.WhenScaleChanges(CoverScreen);
        widgets = new WidgetBoard(WidgetsLayer, widgetServices, showMenu);
        ItemsList.ItemsSource = viewModel.Entries;

        ItemsList.PreviewMouseLeftButtonDown += OnPressed;
        ItemsList.PreviewMouseMove += OnMoved;
        ItemsList.PreviewMouseLeftButtonUp += OnReleased;
        ItemsList.LostMouseCapture += (_, _) => EndMarquee();
        ItemsList.PreviewMouseRightButtonDown += OnRightPressed;
        ItemsList.MouseRightButtonUp += OnRightReleased;
        ItemsList.DragOver += OnDragOver;
        ItemsList.Drop += OnDropped;
        PreviewKeyDown += OnKeyDown;

        Handle = new WindowInteropHelper(this).EnsureHandle();
        var source = HwndSource.FromHwnd(Handle);
        if (source?.CompositionTarget is { } target) target.BackgroundColor = Colors.Transparent;
        source?.AddHook(OnWindowMessage);
        WindowPlatform.Surfaces.HideFromSwitcher(Handle);
        WindowPlatform.Surfaces.MakeTransparent(Handle);
    }

    internal nint Handle { get; }

    // In the order of the screen, and not in the one of the clicks, because renaming numbers the items.
    private IReadOnlyList<DesktopEntryViewModel> SelectedEntries
    {
        get
        {
            var selected = ItemsList.SelectedItems.Cast<DesktopEntryViewModel>().ToHashSet();
            return viewModel.Entries.Where(selected.Contains).ToList();
        }
    }

    private IReadOnlyList<FileItemViewModel> SelectedFiles => SelectedEntries.Where(entry => entry.File is not null).Select(entry => entry.File!).ToList();

    internal void Apply(ShellTheme updated, Rect area)
    {
        theme = updated;
        WindowPalette.Apply(Resources, theme);
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        FontSize = theme.Desktop.FontSize;
        Foreground = ThemeColors.ToBrush(theme.Desktop.TextColor);
        CoverScreen();
        Surface.Margin = new Thickness(area.Left, area.Top, 0, 0);
        Surface.Width = area.Width;
        Surface.Height = area.Height;
        widgets.Apply(theme, area);
    }

    private void CoverScreen() => this.FitTo(new Rect(0, 0, PrimaryScreen.Width, PrimaryScreen.Height));

    internal void PaintGlass() => widgets.PaintGlass();

    internal void SetPaused(bool isPaused) => widgets.SetPaused(isPaused);

    internal void CloseForGood()
    {
        canClose = true;
        widgets.Dispose();
        Close();
    }

    // Alt+F4 with the desktop focused must not remove it.
    protected override void OnClosing(CancelEventArgs arguments)
    {
        arguments.Cancel = !canClose;
        base.OnClosing(arguments);
    }

    private nint OnWindowMessage(nint window, int message, nint first, nint second, ref bool isHandled)
    {
        if (message == PositionChangingMessage) nativeDesktop.ConstrainOrder(window, second);
        return 0;
    }

    private void OnPressed(object sender, MouseButtonEventArgs arguments)
    {
        var entry = FindEntry(arguments.OriginalSource);
        pressedAt = arguments.GetPosition(ItemsList);
        pressedEntry = entry;
        ItemsList.Focus();

        if (entry is null)
        {
            if (Keyboard.Modifiers != ModifierKeys.Control) ItemsList.UnselectAll();
            marqueeStart = pressedAt;
            ItemsList.CaptureMouse();
            arguments.Handled = true;
            return;
        }
        if (arguments.ClickCount == 2)
        {
            pressedEntry = null;
            if (entry.File is { } file) commands.Open(file);
            arguments.Handled = true;
            return;
        }
        // The list would reduce the selection to this item before a drag of all of them could start.
        arguments.Handled = Keyboard.Modifiers == ModifierKeys.None && ItemsList.SelectedItems.Contains(entry);
    }

    private void OnMoved(object sender, MouseEventArgs arguments)
    {
        if (arguments.LeftButton != MouseButtonState.Pressed) return;
        var position = arguments.GetPosition(ItemsList);
        if (marqueeStart is { } start)
        {
            UpdateMarquee(new Rect(start, position));
            arguments.Handled = true;
            return;
        }
        if (pressedEntry is null || (position - pressedAt).Length < SystemParameters.MinimumHorizontalDragDistance * 2) return;
        pressedEntry = null;
        StartDrag();
    }

    private void OnReleased(object sender, MouseButtonEventArgs arguments)
    {
        if (marqueeStart is not null)
        {
            ItemsList.ReleaseMouseCapture();
            return;
        }
        if (pressedEntry is not { } entry) return;
        pressedEntry = null;
        if (Keyboard.Modifiers != ModifierKeys.None) return;
        if (entry.IsStack) viewModel.ToggleStack(entry);
        else SelectOnly(entry);
    }

    private void StartDrag()
    {
        var entries = SelectedEntries;
        var paths = entries.SelectMany(entry => entry.Files).Select(file => file.Item.FullPath).ToArray();
        if (paths.Length == 0) return;
        var data = new DataObject(DataFormats.FileDrop, paths);
        data.SetData(InternalFormat, true);
        DragDrop.DoDragDrop(ItemsList, data, DragDropEffects.Copy | DragDropEffects.Move);
    }

    private static void OnDragOver(object sender, DragEventArgs arguments)
    {
        if (!arguments.Data.GetDataPresent(InternalFormat)) return;
        arguments.Effects = DragDropEffects.Move;
        arguments.Handled = true;
    }

    private void OnDropped(object sender, DragEventArgs arguments)
    {
        var target = FindEntry(arguments.OriginalSource)?.File;
        var entries = SelectedEntries;
        var isInternal = arguments.Data.GetDataPresent(InternalFormat);
        var isOnFolder = target is { Item.IsFolder: true } && !(isInternal && entries.Any(entry => entry.File == target));
        arguments.Handled = true;
        if (isOnFolder) FileDrop.Run(arguments, target!.Item.FullPath, commands);
        else if (isInternal) viewModel.Move(entries, arguments.GetPosition(ItemsList) - pressedAt);
        else FileDrop.Run(arguments, viewModel.CurrentPath, commands);
    }

    private void UpdateMarquee(Rect area)
    {
        Canvas.SetLeft(Marquee, area.Left);
        Canvas.SetTop(Marquee, area.Top);
        Marquee.Width = area.Width;
        Marquee.Height = area.Height;
        Marquee.Visibility = Visibility.Visible;
        foreach (var entry in viewModel.Entries)
        {
            var isInside = area.IntersectsWith(new Rect(entry.Left, entry.Top, entry.CellWidth, entry.CellHeight));
            if (isInside == ItemsList.SelectedItems.Contains(entry)) continue;
            if (isInside) ItemsList.SelectedItems.Add(entry);
            else ItemsList.SelectedItems.Remove(entry);
        }
    }

    private void EndMarquee()
    {
        marqueeStart = null;
        Marquee.Visibility = Visibility.Collapsed;
    }

    private void OnRightPressed(object sender, MouseButtonEventArgs arguments)
    {
        var entry = FindEntry(arguments.OriginalSource);
        if (entry is null) ItemsList.UnselectAll();
        else if (!ItemsList.SelectedItems.Contains(entry)) SelectOnly(entry);
        ItemsList.Focus();
        arguments.Handled = true;
    }

    private void OnRightReleased(object sender, MouseButtonEventArgs arguments)
    {
        var position = arguments.GetPosition(this);
        var point = new Point(Left + position.X, Top + position.Y);
        var entries = FindEntry(arguments.OriginalSource) switch
        {
            null => menu.CreateForDesktop(
                () => showMenu(menu.CreateForTemplates(), point),
                () => showMenu(menu.CreateForOrder(), point),
                () => showMenu(widgets.CreateMenu(), point)),
            { IsStack: true } stack => menu.CreateForStack(stack),
            _ => menu.CreateForFiles(SelectedFiles)
        };
        showMenu(entries, point);
        arguments.Handled = true;
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        // Delete, Enter and Space belong to the note being written.
        if (WidgetsLayer.IsKeyboardFocusWithin) return;
        var key = arguments.Key == Key.System ? arguments.SystemKey : arguments.Key;
        if (key == Key.F5)
        {
            viewModel.Refresh();
            arguments.Handled = true;
            return;
        }
        arguments.Handled = shortcuts.TryRun(Keyboard.Modifiers, key, SelectedFiles);
    }

    private void SelectOnly(DesktopEntryViewModel entry)
    {
        ItemsList.UnselectAll();
        ItemsList.SelectedItem = entry;
    }

    private static DesktopEntryViewModel? FindEntry(object source) => (source as FrameworkElement)?.DataContext as DesktopEntryViewModel;
}
