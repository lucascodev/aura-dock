using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shell;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Dialogs;

internal abstract class GlassWindow : Window
{
    private const double HeaderHeight = 52;
    private readonly DockPanel layout = new();
    private readonly DockPanel header = new() { Margin = new Thickness(16, 0, 16, 0) };

    protected GlassWindow(string title, ShellTheme theme, bool canResize)
    {
        Title = title;
        WindowStyle = WindowStyle.None;
        ResizeMode = canResize ? ResizeMode.CanResize : ResizeMode.CanMinimize;
        Background = Brushes.Transparent;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        FontSize = 14;
        WindowPalette.Apply(Resources, theme);
        SetResourceReference(ForegroundProperty, "Ink");
        WindowChrome.SetWindowChrome(this, new WindowChrome
        {
            CaptionHeight = 0,
            ResizeBorderThickness = new Thickness(canResize ? 6 : 0),
            GlassFrameThickness = new Thickness(-1),
            CornerRadius = new CornerRadius(0),
            UseAeroCaptionButtons = false
        });

        BuildHeader(title, theme);
        layout.SetResourceReference(Panel.BackgroundProperty, "Surface");
        Content = layout;
        SourceInitialized += (_, _) => WindowGlass.Apply(this, theme.Files.Mode == ColorMode.Dark);
        PreviewKeyDown += OnKeyDown;
    }

    protected void SetBody(UIElement body) => layout.Children.Add(body);

    protected void AddTool(FrameworkElement tool)
    {
        DockPanel.SetDock(tool, System.Windows.Controls.Dock.Right);
        tool.VerticalAlignment = VerticalAlignment.Center;
        header.Children.Insert(1, tool);
    }

    private void BuildHeader(string title, ShellTheme theme)
    {
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
        buttons.Children.Add(CreateWindowButton("#FF5F57", T("Close"), Close));
        buttons.Children.Add(CreateWindowButton("#FEBC2E", T("Minimize"), () => WindowState = WindowState.Minimized));
        WindowControls.UseSymbols(buttons, theme);
        header.Children.Add(buttons);
        header.Children.Add(new TextBlock { Text = title, FontSize = 16, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center });

        var handle = new Border { Child = header, Height = HeaderHeight, Background = Brushes.Transparent };
        handle.MouseLeftButtonDown += (_, _) => DragMove();
        DockPanel.SetDock(handle, System.Windows.Controls.Dock.Top);
        layout.Children.Add(handle);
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
