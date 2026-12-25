using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shell;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Dialogs;

internal abstract class GlassWindow : Window, IThemedWindow
{
    private const double HeaderHeight = 52;
    private readonly DockPanel layout = new();
    private readonly DockPanel header = new() { Margin = new Thickness(16, 0, 16, 0) };
    private readonly WindowButtons windowButtons;
    private ShellTheme theme;

    protected GlassWindow(string title, ShellTheme theme, bool canResize)
    {
        this.theme = theme;
        Title = title;
        WindowStyle = WindowStyle.None;
        ResizeMode = canResize ? ResizeMode.CanResize : ResizeMode.CanMinimize;
        Background = Brushes.Transparent;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        FontSize = 14;
        WindowLook.Apply(this, theme);
        SetResourceReference(ForegroundProperty, "Ink");
        WindowChrome.SetWindowChrome(this, new WindowChrome
        {
            CaptionHeight = 0,
            ResizeBorderThickness = new Thickness(canResize ? 6 : 0),
            GlassFrameThickness = new Thickness(-1),
            CornerRadius = new CornerRadius(0),
            UseAeroCaptionButtons = false
        });

        windowButtons = BuildHeader(title);
        windowButtons.Apply(theme);
        layout.SetResourceReference(Panel.BackgroundProperty, "Surface");
        Content = layout;
        SourceInitialized += (_, _) => WindowGlass.Apply(this, this.theme.Files.Mode == ColorMode.Dark);
        PreviewKeyDown += OnKeyDown;
    }

    public void Apply(ShellTheme updated)
    {
        if (WindowLook.IsSame(theme, updated)) return;
        theme = updated;
        WindowLook.Apply(this, theme);
        windowButtons.Apply(theme);
        OnThemeChanged(theme);
    }

    // For what a window draws with the colors of the theme.
    protected virtual void OnThemeChanged(ShellTheme theme)
    {
    }

    protected void SetBody(UIElement body) => layout.Children.Add(body);

    protected void AddTool(FrameworkElement tool)
    {
        DockPanel.SetDock(tool, System.Windows.Controls.Dock.Right);
        tool.VerticalAlignment = VerticalAlignment.Center;
        header.Children.Insert(1, tool);
    }

    private WindowButtons BuildHeader(string title)
    {
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
        buttons.Children.Add(CreateWindowButton("#FF5F57", T("Close"), Close));
        buttons.Children.Add(CreateWindowButton("#FEBC2E", T("Minimize"), () => WindowState = WindowState.Minimized));
        header.Children.Add(buttons);
        header.Children.Add(new TextBlock { Text = title, FontSize = 16, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center });

        var handle = new Border { Child = header, Height = HeaderHeight, Background = Brushes.Transparent };
        handle.MouseLeftButtonDown += (_, _) => DragMove();
        DockPanel.SetDock(handle, System.Windows.Controls.Dock.Top);
        layout.Children.Add(handle);
        return new WindowButtons(buttons);
    }

    private static Button CreateWindowButton(string color, string toolTip, Action execute)
    {
        var button = new Button { Style = (Style)Application.Current.FindResource("WindowButton"), Background = ThemeColors.ToBrush(color), ToolTip = toolTip };
        button.Click += (_, _) => execute();
        return button;
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        var closes = arguments.Key == Key.W && Keyboard.Modifiers == ModifierKeys.Control;
        if (!closes) return;
        arguments.Handled = true;
        Close();
    }
}
