using AuraDock.Domain.DesktopArea.Grid;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming.Input;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming.Windowing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal static class SettingsCatalog
{
    private static string HeadersTitle => T("Header of the apps");

    private static string DesktopTitle => T("Desktop");

    public static SettingsSection Desktop => Sections.First(section => section.Title == DesktopTitle);

    public static SettingsSection Headers => Sections.First(section => section.Title == HeadersTitle);

    public static IReadOnlyList<SettingsSection> Sections { get; } =
    [
        new(T("Theme"), "\uE790",
        [
            new ColorSetting(T("Accent color"), t => t.Appearance.AccentColor, (t, v) => t with { Appearance = t.Appearance with { AccentColor = v } }),
            new RangeSetting(T("Corners of everything"), 0, 40, 1, "px", t => t.Dock.CornerRadius, (t, v) => t with { Dock = t.Dock with { CornerRadius = v }, Menu = t.Menu with { CornerRadius = Math.Round(v / 2) }, Panels = t.Panels with { CornerRadius = null } }, T("Adjusts the dock and the menus at once.")),
            ChoiceSetting.Create(T("Font"), t => t.Appearance.FontFamily, (t, v) => t with { Appearance = t.Appearance with { FontFamily = v } },
                [("Segoe UI", "Segoe UI Variable Text, Segoe UI"), ("Bahnschrift", "Bahnschrift"), ("Georgia", "Georgia"), ("Consolas", "Consolas")]),
            ChoiceSetting.Create(T("Icon style"), t => t.Appearance.IconStyle, (t, v) => t with { Appearance = t.Appearance with { IconStyle = v } },
                [(T("Original"), IconStyle.Original), (T("Colorful"), IconStyle.Vivid), (T("One color"), IconStyle.SingleColor), (T("Glass"), IconStyle.Glass), (T("Gray"), IconStyle.Gray)]),
            new ColorSetting(T("Icon color"), t => t.Appearance.IconColor, (t, v) => t with { Appearance = t.Appearance with { IconColor = v } }, false, T("Applies to the One color style.")),
            new ColorSetting(T("Border color"), t => t.Appearance.BorderColor, (t, v) => t with { Appearance = t.Appearance with { BorderColor = v } }),
            new RangeSetting(T("Border thickness"), 0, 6, 1, "px", t => t.Appearance.BorderThickness, (t, v) => t with { Appearance = t.Appearance with { BorderThickness = v } }),
            Percent(T("Border opacity"), t => t.Appearance.BorderOpacity, (t, v) => t with { Appearance = t.Appearance with { BorderOpacity = v } }),
            Percent(T("Shadow"), t => t.Appearance.ShadowOpacity, (t, v) => t with { Appearance = t.Appearance with { ShadowOpacity = v } })
        ]),
        new("Dock", "\uE90E",
        [
            ChoiceSetting.Create(T("Position"), t => t.Dock.Position, (t, v) => t with { Dock = t.Dock with { Position = v } },
                [(T("Bottom"), DockPosition.Bottom), (T("Left"), DockPosition.Left), (T("Right"), DockPosition.Right)]),
            ChoiceSetting.Create(T("Shape on the side"), t => t.Dock.SideShape, (t, v) => t with { Dock = t.Dock with { SideShape = v } },
                [(T("From the style"), DockSideShape.Automatic), (T("Whole side"), DockSideShape.WholeSide), (T("Floating"), DockSideShape.Floating)], T("In GNOME and KDE, the dock takes the whole side.")),
            new RangeSetting(T("Icon size"), 24, 96, 1, "px", t => t.Dock.IconSize, (t, v) => t with { Dock = t.Dock with { IconSize = v } }),
            new ToggleSetting(T("Magnify under the mouse"), t => t.Dock.Magnify, (t, v) => t with { Dock = t.Dock with { Magnify = v } }),
            new RangeSetting(T("Magnified size"), 30, 150, 1, "px", t => t.Dock.MagnifiedSize, (t, v) => t with { Dock = t.Dock with { MagnifiedSize = v } }),
            new RangeSetting(T("Magnification reach"), 60, 300, 5, "px", t => t.Dock.MagnifyRadius, (t, v) => t with { Dock = t.Dock with { MagnifyRadius = v } }),
            new RangeSetting(T("Space between icons"), 0, 24, 1, "px", t => t.Dock.IconSpacing, (t, v) => t with { Dock = t.Dock with { IconSpacing = v } }),
            new RangeSetting(T("Corners"), 0, 50, 1, "px", t => t.Dock.CornerRadius, (t, v) => t with { Dock = t.Dock with { CornerRadius = v } }),
            new RangeSetting(T("Distance from the edge"), 0, 40, 1, "px", t => t.Dock.EdgeDistance, (t, v) => t with { Dock = t.Dock with { EdgeDistance = v } }),
            new RangeSetting(T("Blur"), 0, 100, 1, "px", t => t.Dock.Blur, (t, v) => t with { Dock = t.Dock with { Blur = v } }),
            new ColorSetting(T("Glass color"), t => t.Dock.TintColor, (t, v) => t with { Dock = t.Dock with { TintColor = v } }),
            Percent(T("Color strength"), t => t.Dock.TintOpacity, (t, v) => t with { Dock = t.Dock with { TintOpacity = v } }),
            ChoiceSetting.Create(T("Icon shape"), t => t.Dock.IconShape, (t, v) => t with { Dock = t.Dock with { IconShape = v } },
                [(T("Rounded"), IconShape.Rounded), (T("Circle"), IconShape.Circle), (T("No background"), IconShape.None)]),
            ChoiceSetting.Create(T("Open app indicator"), t => t.Dock.Indicator, (t, v) => t with { Dock = t.Dock with { Indicator = v } },
                [(T("Dot"), IndicatorStyle.Dot), (T("Line"), IndicatorStyle.Line), (T("Highlight"), IndicatorStyle.Highlight), (T("None"), IndicatorStyle.None)]),
            new ToggleSetting(T("Apps button at the end"), t => t.Dock.LauncherAtEnd, (t, v) => t with { Dock = t.Dock with { LauncherAtEnd = v } }),
            new ToggleSetting(T("Name above the icon"), t => t.Dock.ShowLabels, (t, v) => t with { Dock = t.Dock with { ShowLabels = v } }),
            ChoiceSetting.Create(T("Click on an app with several windows"), t => t.Dock.ManyWindows, (t, v) => t with { Dock = t.Dock with { ManyWindows = v } },
                [(T("Choose the window"), ManyWindowsAction.Choose), (T("Switch between them"), ManyWindowsAction.Cycle)]),
            new ToggleSetting(T("Show open apps"), t => t.Dock.ShowRunningApps, (t, v) => t with { Dock = t.Dock with { ShowRunningApps = v } }),
            new ToggleSetting(T("Show minimized windows"), t => t.Dock.ShowMinimizedWindows, (t, v) => t with { Dock = t.Dock with { ShowMinimizedWindows = v } }),
            new ToggleSetting(T("Show trash"), t => t.Dock.ShowRecycleBin, (t, v) => t with { Dock = t.Dock with { ShowRecycleBin = v } }),
            new ToggleSetting(T("Hide automatically"), t => t.Dock.AutoHide, (t, v) => t with { Dock = t.Dock with { AutoHide = v } })
        ]),
        new(T("Animations"), "\uE768",
        [
            ChoiceSetting.Create(T("When opening an app"), t => t.Animation.Launch, (t, v) => t with { Animation = t.Animation with { Launch = v } },
                [(T("Bounce"), LaunchAnimation.Bounce), (T("Pulse"), LaunchAnimation.Pulse), (T("Spin"), LaunchAnimation.Spin), (T("None", "feminine"), LaunchAnimation.None)]),
            new RangeSetting(T("Bounce height"), 0, 80, 1, "px", t => t.Animation.BounceHeight, (t, v) => t with { Animation = t.Animation with { BounceHeight = v } }),
            new RangeSetting(T("Repetitions"), 1, 10, 1, "x", t => t.Animation.Repetitions, (t, v) => t with { Animation = t.Animation with { Repetitions = (int)v } }),
            new RangeSetting(T("Duration of each repetition"), 100, 1500, 20, "ms", t => t.Animation.RepetitionDurationMs, (t, v) => t with { Animation = t.Animation with { RepetitionDurationMs = (int)v } }),
            new RangeSetting(T("Magnification smoothness"), 0, 300, 10, "ms", t => t.Animation.MagnifySmoothingMs, (t, v) => t with { Animation = t.Animation with { MagnifySmoothingMs = (int)v } }),
            ChoiceSetting.Create(T("When minimizing and bringing back"), t => t.Animation.Minimize, (t, v) => t with { Animation = t.Animation with { Minimize = v } },
                [(T("Genie"), MinimizeAnimation.Genie), (T("Shrink"), MinimizeAnimation.Scale), (T("From Windows"), MinimizeAnimation.None)], T("While the dock is open, it replaces the animation of Windows.")),
            new RangeSetting(T("Duration when minimizing"), 150, 1500, 10, "ms", t => t.Animation.MinimizeDurationMs, (t, v) => t with { Animation = t.Animation with { MinimizeDurationMs = (int)v } }),
            new ToggleSetting(T("Animate when zooming and restoring"), t => t.Animation.AnimateZoom, (t, v) => t with { Animation = t.Animation with { AnimateZoom = v } }, T("Applies to the green button and to the menu of the top bar.")),
            new RangeSetting(T("Duration when zooming"), 80, 800, 10, "ms", t => t.Animation.ZoomDurationMs, (t, v) => t with { Animation = t.Animation with { ZoomDurationMs = (int)v } }),
            ChoiceSetting.Create(T("How menus appear"), t => t.Menu.Entrance, (t, v) => t with { Menu = t.Menu with { Entrance = v } },
                [(T("Grow"), PopupEntrance.Grow), (T("Slide"), PopupEntrance.Slide), (T("Fade"), PopupEntrance.Fade), (T("None", "feminine"), PopupEntrance.None)]),
            new RangeSetting(T("Duration of the menus"), 0, 800, 10, "ms", t => t.Menu.EntranceDurationMs, (t, v) => t with { Menu = t.Menu with { EntranceDurationMs = (int)v } })
        ]),
        new(T("Top bar"), "\uE75B",
        [
            ChoiceSetting.Create(T("Place"), t => t.TopBar.Placement, (t, v) => t with { TopBar = t.TopBar with { Placement = v } },
                [(T("At the top"), BarPlacement.Top), (T("Together with the dock"), BarPlacement.WithDock)], T("With the dock at the bottom, the two become one panel from side to side. The height and the background are the ones of the dock.")),
            new RangeSetting(T("Height"), 20, 50, 1, "px", t => t.TopBar.Height, (t, v) => t with { TopBar = t.TopBar with { Height = v } }),
            ChoiceSetting.Create(T("Background"), t => t.TopBar.Background, (t, v) => t with { TopBar = t.TopBar with { Background = v } },
                [(T("Transparent"), BarBackground.Transparent), (T("Glass"), BarBackground.Glass), (T("Solid"), BarBackground.Solid)]),
            new ColorSetting(T("Background color"), t => t.TopBar.BackgroundColor, (t, v) => t with { TopBar = t.TopBar with { BackgroundColor = v } }, false, T("Applies to the solid background.")),
            new ColorSetting(T("Text color"), t => t.TopBar.TextColor, (t, v) => t with { TopBar = t.TopBar with { TextColor = v } }, true),
            new RangeSetting(T("Text size"), 10, 20, 1, "px", t => t.TopBar.FontSize, (t, v) => t with { TopBar = t.TopBar with { FontSize = v } }),
            ChoiceSetting.Create(T("Left corner"), t => t.TopBar.Menu, (t, v) => t with { TopBar = t.TopBar with { Menu = v } },
                [(T("System menu"), BarMenu.System), (T("Activities"), BarMenu.Activities)], T("Activities shows every open window and the search.")),
            new ToggleSetting(T("Open Activities when touching the corner of the screen"), t => t.TopBar.HotCorner, (t, v) => t with { TopBar = t.TopBar with { HotCorner = v } }),
            new ToggleSetting(T("Buttons of the active window"), t => t.TopBar.ShowWindowButtons, (t, v) => t with { TopBar = t.TopBar with { ShowWindowButtons = v } }, T("Close, minimize and zoom the window in use.")),
            new ToggleSetting(T("Name of the active app"), t => t.TopBar.ShowActiveApp, (t, v) => t with { TopBar = t.TopBar with { ShowActiveApp = v } }),
            new ToggleSetting(T("Icons of the apps open in the background"), t => t.TopBar.ShowTray, (t, v) => t with { TopBar = t.TopBar with { ShowTray = v } }, T("The tray of Windows. Ctrl+click an icon to hide that app.")),
            new ListSetting(T("Hidden icons"), t => t.TopBar.HiddenTrayApps, (t, v) => t with { TopBar = t.TopBar with { HiddenTrayApps = v } }, T("None."), T("Click a name to show it again.")),
            new ToggleSetting(T("Network and sound"), t => t.TopBar.ShowNetworkAndSound, (t, v) => t with { TopBar = t.TopBar with { ShowNetworkAndSound = v } }),
            new ToggleSetting(T("Search button"), t => t.TopBar.ShowSearch, (t, v) => t with { TopBar = t.TopBar with { ShowSearch = v } }),
            new ToggleSetting(T("Quick settings"), t => t.TopBar.ShowQuickSettings, (t, v) => t with { TopBar = t.TopBar with { ShowQuickSettings = v } }),
            new ToggleSetting(T("Date"), t => t.TopBar.ShowDate, (t, v) => t with { TopBar = t.TopBar with { ShowDate = v } }),
            ChoiceSetting.Create(T("Date format"), t => t.TopBar.DateFormat, (t, v) => t with { TopBar = t.TopBar with { DateFormat = v } },
                [(T("With the weekday"), BarDate.Weekday), (T("Day and month"), BarDate.Day), (T("Numbers"), BarDate.Numbers)]),
            new ToggleSetting(T("Button to show the desktop"), t => t.TopBar.ShowDesktopButton, (t, v) => t with { TopBar = t.TopBar with { ShowDesktopButton = v } }, T("At the end of the panel, when the bar is together with the dock.")),
            new ToggleSetting(T("Seconds"), t => t.TopBar.ShowSeconds, (t, v) => t with { TopBar = t.TopBar with { ShowSeconds = v } }),
            ChoiceSetting.Create(T("Clock"), t => t.TopBar.Clock, (t, v) => t with { TopBar = t.TopBar with { Clock = v } },
                [(T("On the right"), ClockPlacement.Right), (T("In the center"), ClockPlacement.Center)])
        ]),
        new(HeadersTitle, "\uE737",
        [
            new ToggleSetting(T("Use the Aura Dock header in the apps"), t => t.Header.Enabled, (t, v) => t with { Header = t.Header with { Enabled = v } }, T("Applies while the dock is open.")),
            ChoiceSetting.Create(T("Buttons"), t => t.Header.Buttons, (t, v) => t with { Header = t.Header with { Buttons = v } },
                [(T("Colorful"), WindowButtonStyle.Colors), (T("Symbols"), WindowButtonStyle.Symbols), (T("Arrows"), WindowButtonStyle.Arrows)]),
            new ToggleSetting(T("Replace the buttons of apps with their own header"), t => t.Header.ReplaceAppButtons, (t, v) => t with { Header = t.Header with { ReplaceAppButtons = v } }, T("Browsers, VS Code, Terminal and others. The buttons go on the right, in place of the original ones.")),
            new ColorSetting(T("Background color"), t => t.Header.BackgroundColor, (t, v) => t with { Header = t.Header with { BackgroundColor = v } }, true, T("Automatic follows the light or dark appearance of Files.")),
            new ColorSetting(T("Text color"), t => t.Header.TextColor, (t, v) => t with { Header = t.Header with { TextColor = v } }, true),
            new RangeSetting(T("Text size"), 10, 18, 1, "px", t => t.Header.FontSize, (t, v) => t with { Header = t.Header with { FontSize = v } }),
            new ToggleSetting(T("Window title"), t => t.Header.ShowTitle, (t, v) => t with { Header = t.Header with { ShowTitle = v } }),
            new ListSetting(T("Apps with the Windows header"), t => t.Header.ExcludedApps, (t, v) => t with { Header = t.Header with { ExcludedApps = v } }, T("None."), T("To include an app, right-click its header.")),
            new ListSetting(T("Apps that cannot stay stuck on top"), t => t.Header.UnpinnedApps, (t, v) => t with { Header = t.Header with { UnpinnedApps = v } }, T("None."), T("Aura Dock releases these apps when they cover the others without you asking."))
        ]),
        new(T("Window snapping"), "\uE8A9",
        [
            new ToggleSetting(T("Use the Aura Dock snap bar"), t => t.Snap.Enabled, (t, v) => t with { Snap = t.Snap with { Enabled = v } }, T("Drag a window to the top. The one of Windows comes back when the dock closes.")),
            new ToggleSetting(T("Resize neighboring windows together"), t => t.Snap.ResizesTogether, (t, v) => t with { Snap = t.Snap with { ResizesTogether = v } }, T("Drag the border between two windows side by side: one shrinks and the other grows.")),
            new ToggleSetting(T("Show where the window will go"), t => t.Snap.ShowPreview, (t, v) => t with { Snap = t.Snap with { ShowPreview = v } }),
            new RangeSetting(T("Space between the windows"), 0, 24, 2, "px", t => t.Snap.Gap, (t, v) => t with { Snap = t.Snap with { Gap = v } })
        ]),
        new(DesktopTitle, "\uE7F4",
        [
            new ToggleSetting(T("Use the Aura Dock desktop"), t => t.Desktop.Enabled, (t, v) => t with { Desktop = t.Desktop with { Enabled = v } }, T("When off, the Windows icons come back. Your files are the same in both.")),
            new ToggleSetting(T("Show widgets"), t => t.Desktop.ShowWidgets, (t, v) => t with { Desktop = t.Desktop with { ShowWidgets = v } }, T("To add or remove one, right-click the background.")),
            new ToggleSetting(T("Use stacks"), t => t.Desktop.UseStacks, (t, v) => t with { Desktop = t.Desktop with { UseStacks = v } }, T("Groups the files by type. Click a stack to open it.")),
            ChoiceSetting.Create(T("Sort by"), t => t.Desktop.Order, (t, v) => t with { Desktop = t.Desktop with { Order = v } },
                [(T("Free"), DesktopOrder.Free), (T("Name"), DesktopOrder.Name), (T("Type"), DesktopOrder.Type), (T("Date"), DesktopOrder.Modified), (T("Size"), DesktopOrder.Size)], T("With Free, each icon stays where you drop it.")),
            ChoiceSetting.Create(T("Start from the"), t => t.Desktop.Side, (t, v) => t with { Desktop = t.Desktop with { Side = v } },
                [(T("Right"), DesktopSide.Right), (T("Left"), DesktopSide.Left)]),
            new RangeSetting(T("Icon size"), 32, 128, 2, "px", t => t.Desktop.IconSize, (t, v) => t with { Desktop = t.Desktop with { IconSize = v } }),
            new RangeSetting(T("Space between icons"), 0, 60, 1, "px", t => t.Desktop.Spacing, (t, v) => t with { Desktop = t.Desktop with { Spacing = v } }),
            new RangeSetting(T("Text size"), 10, 20, 1, "px", t => t.Desktop.FontSize, (t, v) => t with { Desktop = t.Desktop with { FontSize = v } }),
            new ColorSetting(T("Text color"), t => t.Desktop.TextColor, (t, v) => t with { Desktop = t.Desktop with { TextColor = v } })
        ]),
        new(T("Menus and panels"), "\uE700",
        [
            new ColorSetting(T("Background color"), t => t.Menu.BackgroundColor, (t, v) => t with { Menu = t.Menu with { BackgroundColor = v } }),
            Percent(T("Background opacity"), t => t.Menu.BackgroundOpacity, (t, v) => t with { Menu = t.Menu with { BackgroundOpacity = v } }),
            new ColorSetting(T("Text color"), t => t.Menu.TextColor, (t, v) => t with { Menu = t.Menu with { TextColor = v } }),
            new RangeSetting(T("Corners"), 0, 30, 1, "px", t => t.Menu.CornerRadius, (t, v) => t with { Menu = t.Menu with { CornerRadius = v } }),
            new RangeSetting(T("Row height"), 0, 20, 1, "px", t => t.Menu.RowPadding, (t, v) => t with { Menu = t.Menu with { RowPadding = v } }),
            new ToggleSetting(T("Use the Aura Dock calendar and settings"), t => t.Panels.Enabled, (t, v) => t with { Panels = t.Panels with { Enabled = v } }, T("When off, it opens the Windows panels.")),
            ChoiceSetting.Create(T("Calendar and notifications"), t => t.Panels.Layout, (t, v) => t with { Panels = t.Panels with { Layout = v } },
                [(T("One above the other"), PanelLayout.Stacked), (T("Side by side"), PanelLayout.SideBySide)]),
            ChoiceSetting.Create(T("Quick settings"), t => t.Panels.Tiles, (t, v) => t with { Panels = t.Panels with { Tiles = v } },
                [(T("Cards"), TileStyle.Cards), (T("Pills"), TileStyle.Pills), (T("Floating", "tiles"), TileStyle.Modules)]),
            new RangeSetting(T("Corners of the panels"), 0, 40, 1, "px", t => t.Panels.CornerRadius ?? t.Menu.CornerRadius, (t, v) => t with { Panels = t.Panels with { CornerRadius = v } }),
            new RangeSetting(T("Width of the panels"), 270, 500, 5, "px", t => t.Panels.Width, (t, v) => t with { Panels = t.Panels with { Width = v } }),
            ChoiceSetting.Create(T("Mark of the current day"), t => t.Panels.Today, (t, v) => t with { Panels = t.Panels with { Today = v } },
                [(T("Circle"), DayMarker.Circle), (T("Square"), DayMarker.Square)]),
            new ToggleSetting(T("Notifications in the calendar"), t => t.Panels.ShowNotifications, (t, v) => t with { Panels = t.Panels with { ShowNotifications = v } }),
            new ToggleSetting(T("Music control"), t => t.Panels.ShowMedia, (t, v) => t with { Panels = t.Panels with { ShowMedia = v } }),
            new ToggleSetting(T("Focus timer"), t => t.Panels.ShowFocusTimer, (t, v) => t with { Panels = t.Panels with { ShowFocusTimer = v } }),
            new RangeSetting(T("Columns of the quick settings"), 1, 4, 1, "", t => t.Panels.QuickSettingsColumns, (t, v) => t with { Panels = t.Panels with { QuickSettingsColumns = (int)v } })
        ]),
        new(T("Start menu"), "\uE71D",
        [
            new ToggleSetting(T("Use the Aura Dock start menu"), t => t.Launcher.Enabled, (t, v) => t with { Launcher = t.Launcher with { Enabled = v } }, T("When off, the Apps button opens the Windows Start menu.")),
            ChoiceSetting.Create(T("Layout"), t => t.Launcher.Layout, (t, v) => t with { Launcher = t.Launcher with { Layout = v } },
                [(T("Full screen"), LauncherLayout.FullScreen), (T("Panel"), LauncherLayout.Panel), (T("List"), LauncherLayout.List), (T("Menu"), LauncherLayout.Menu)]),
            new RangeSetting(T("Columns"), 3, 12, 1, "", t => t.Launcher.Columns, (t, v) => t with { Launcher = t.Launcher with { Columns = (int)v } }),
            new RangeSetting(T("Icon size"), 32, 120, 2, "px", t => t.Launcher.IconSize, (t, v) => t with { Launcher = t.Launcher with { IconSize = v } }),
            new RangeSetting(T("Background blur"), 0, 100, 1, "px", t => t.Launcher.Blur, (t, v) => t with { Launcher = t.Launcher with { Blur = v } }),
            new ToggleSetting(T("Search field"), t => t.Launcher.ShowSearch, (t, v) => t with { Launcher = t.Launcher with { ShowSearch = v } }),
            new ToggleSetting(T("Power buttons"), t => t.Launcher.ShowPower, (t, v) => t with { Launcher = t.Launcher with { ShowPower = v } })
        ]),
        new(T("Shortcuts"), "\uE765",
        [
            ChoiceSetting.Create(T("Same keys as in"), t => t.Shortcuts.Keys, (t, v) => t with { Shortcuts = t.Shortcuts with { Keys = v } },
                [(T("The chosen style"), ShortcutKeys.Automatic), ("macOS", ShortcutKeys.Mac), ("GNOME", ShortcutKeys.Gnome), ("KDE", ShortcutKeys.Kde), ("Windows", ShortcutKeys.Windows)],
                T("The Windows key stands for Command on a Mac, and for Super or Meta on Linux.")),
            new InformationSetting(T("Shortcuts in use"), ShortcutList.Get, T("When one is turned off, its keys go back to Windows.")),
            new ToggleSetting(T("Use the Windows key"), t => t.Shortcuts.Launcher, (t, v) => t with { Shortcuts = t.Shortcuts with { Launcher = v } }),
            ChoiceSetting.Create(T("What the Windows key opens"), t => t.Shortcuts.WindowsKeyOpens, (t, v) => t with { Shortcuts = t.Shortcuts with { WindowsKeyOpens = v } },
                [("Apps", LauncherTarget.Apps), (T("Activities"), LauncherTarget.Overview)]),
            new ToggleSetting(T("Files"), t => t.Shortcuts.Files, (t, v) => t with { Shortcuts = t.Shortcuts with { Files = v } }),
            new ToggleSetting(T("Settings"), t => t.Shortcuts.Settings, (t, v) => t with { Shortcuts = t.Shortcuts with { Settings = v } }),
            new ToggleSetting("Terminal", t => t.Shortcuts.Terminal, (t, v) => t with { Shortcuts = t.Shortcuts with { Terminal = v } }),
            new ToggleSetting(T("Quick settings"), t => t.Shortcuts.QuickSettings, (t, v) => t with { Shortcuts = t.Shortcuts with { QuickSettings = v } }),
            new ToggleSetting(T("Calendar and notifications"), t => t.Shortcuts.Notifications, (t, v) => t with { Shortcuts = t.Shortcuts with { Notifications = v } }),
            new ToggleSetting(T("Search"), t => t.Shortcuts.Search, (t, v) => t with { Shortcuts = t.Shortcuts with { Search = v } }),
            new ToggleSetting(T("Task Manager"), t => t.Shortcuts.TaskManager, (t, v) => t with { Shortcuts = t.Shortcuts with { TaskManager = v } }),
            new ToggleSetting(T("Control the windows"), t => t.Shortcuts.WindowControl, (t, v) => t with { Shortcuts = t.Shortcuts with { WindowControl = v } }, T("Minimize, hide, maximize, close the app and open Activities.")),
            new ToggleSetting(T("Apps of the dock by number"), t => t.Shortcuts.DockApps, (t, v) => t with { Shortcuts = t.Shortcuts with { DockApps = v } }, T("The Windows key with a number opens the app in that position.")),
            new ToggleSetting(T("Lock, take a screenshot and hide the dock"), t => t.Shortcuts.System, (t, v) => t with { Shortcuts = t.Shortcuts with { System = v } })
        ]),
        new(T("Mouse"), "\uE962",
        [
            ChoiceSetting.Create(T("Wheel over an icon of the dock"), t => t.Mouse.DockWheel, (t, v) => t with { Mouse = t.Mouse with { DockWheel = v } },
                [(T("Does nothing"), DockWheel.None), (T("Switches between the windows of the app"), DockWheel.SwitchWindows), (T("Changes the volume"), DockWheel.Volume)]),
            ChoiceSetting.Create(T("Middle button on an icon of the dock"), t => t.Mouse.MiddleClick, (t, v) => t with { Mouse = t.Mouse with { MiddleClick = v } },
                [(T("Does nothing"), DockMiddleClick.None), (T("Opens a new window"), DockMiddleClick.NewWindow), (T("Minimizes the windows"), DockMiddleClick.Minimize), (T("Closes the windows"), DockMiddleClick.Close)]),
            new ToggleSetting(T("Minimize by clicking the icon of the window in use"), t => t.Mouse.ClickMinimizes, (t, v) => t with { Mouse = t.Mouse with { ClickMinimizes = v } }),
            new ToggleSetting(T("Change the volume with the wheel over the sound"), t => t.Mouse.WheelChangesVolume, (t, v) => t with { Mouse = t.Mouse with { WheelChangesVolume = v } }, T("In the bar. The middle button mutes."))
        ]),
        new(T("Files"), "\uE8B7",
        [
            ChoiceSetting.Create(T("Appearance"), t => t.Files.Mode, (t, v) => t with { Files = t.Files with { Mode = v } },
                [(T("Dark"), ColorMode.Dark), (T("Light"), ColorMode.Light)], T("Also applies to this window. Appears after reopening.")),
            new ColorSetting(T("Folder color"), t => t.Files.FolderColor, (t, v) => t with { Files = t.Files with { FolderColor = v } }),
            Percent(T("Window opacity"), t => t.Files.BackgroundOpacity, (t, v) => t with { Files = t.Files with { BackgroundOpacity = v } }),
            new RangeSetting(T("Icon size"), 32, 140, 2, "px", t => t.Files.IconSize, (t, v) => t with { Files = t.Files with { IconSize = v } }),
            new ToggleSetting(T("Show hidden files"), t => t.Files.ShowHidden, (t, v) => t with { Files = t.Files with { ShowHidden = v } }),
            new ToggleSetting(T("Show the file transfers in Aura Dock"), t => t.Files.ShowTransfers, (t, v) => t with { Files = t.Files with { ShowTransfers = v } }, T("Takes the place of the copy window of Windows, which still appears for questions and errors."))
        ])
    ];

    private static RangeSetting Percent(string label, Func<ShellTheme, double> get, Func<ShellTheme, double, ShellTheme> set) =>
        new(label, 0, 100, 1, "%", theme => Math.Round(get(theme) * 100), (theme, value) => set(theme, value / 100));
}
