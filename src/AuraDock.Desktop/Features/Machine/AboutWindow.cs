using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Machine;
using AuraDock.UseCases.Storage.Analysis;

namespace AuraDock.Desktop.Features.Machine;

internal sealed class AboutWindow : GlassWindow
{
    private readonly MachineInformation machine;
    private readonly ContentControl screen = new() { Focusable = false };

    public AboutWindow(MachineInformation machine, ShellTheme theme, Action openMore) : base(T("About this PC"), theme, false)
    {
        this.machine = machine;
        Width = 460;
        SizeToContent = SizeToContent.Height;

        var body = new StackPanel { Margin = new Thickness(32, 4, 32, 28) };
        screen.Content = CreateScreen(theme);
        body.Children.Add(screen);
        body.Children.Add(CreateCentered(machine.ComputerName, 24, FontWeights.Bold, 1));
        body.Children.Add(CreateCentered(machine.Model, 13, FontWeights.Normal, 0.65));
        foreach (var (label, value) in GetRows()) body.Children.Add(CreateRow(label, value));
        foreach (var drive in machine.Drives) body.Children.Add(CreateDrive(drive));
        body.Children.Add(CreateActions(openMore));
        SetBody(body);
    }

    protected override void OnThemeChanged(ShellTheme theme) => screen.Content = CreateScreen(theme);

    private IEnumerable<(string Label, string Value)> GetRows()
    {
        yield return (T("Processor"), $"{machine.Processor} ({machine.LogicalProcessors} threads)");
        yield return (T("Memory"), FormatMemory(machine.MemoryBytes));
        yield return (T("Graphics card"), string.Join("\n", machine.Graphics));
        yield return (T("System"), machine.WindowsName);
        yield return (T("Version"), machine.WindowsVersion);
        yield return (T("Up for"), FormatUptime(machine.Uptime));
    }

    private static Canvas CreateScreen(ShellTheme theme)
    {
        var canvas = new Canvas { Width = 150, Height = 116, Margin = new Thickness(0, 0, 0, 10) };
        var screen = new Rectangle
        {
            Width = 150,
            Height = 86,
            RadiusX = 9,
            RadiusY = 9,
            StrokeThickness = 5,
            Stroke = ThemeColors.ToBrush("#2B2B30"),
            Fill = new LinearGradientBrush(ThemeColors.ToBrush(theme.Files.FolderColor).Color, ThemeColors.ToBrush(theme.Appearance.AccentColor).Color, 40)
        };
        var dock = new Rectangle { Width = 62, Height = 9, RadiusX = 4, RadiusY = 4, Fill = ThemeColors.ToBrush("#FFFFFF", 0.7) };
        var stand = new Polygon { Points = [new Point(60, 86), new Point(90, 86), new Point(95, 108), new Point(55, 108)], Fill = ThemeColors.ToBrush("#9A9CA4") };
        var foot = new Rectangle { Width = 60, Height = 5, RadiusX = 2.5, RadiusY = 2.5, Fill = ThemeColors.ToBrush("#C4C6CD") };
        Place(canvas, stand, 0, 0);
        Place(canvas, screen, 0, 0);
        Place(canvas, dock, 44, 68);
        Place(canvas, foot, 45, 107);
        return canvas;
    }

    private static void Place(Canvas canvas, UIElement element, double left, double top)
    {
        Canvas.SetLeft(element, left);
        Canvas.SetTop(element, top);
        canvas.Children.Add(element);
    }

    private static TextBlock CreateCentered(string text, double size, FontWeight weight, double opacity) =>
        new() { Text = text, FontSize = size, FontWeight = weight, Opacity = opacity, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, opacity < 1 ? 18 : 2) };

    private static Grid CreateRow(string label, string value)
    {
        var row = new Grid { Margin = new Thickness(0, 4, 0, 4) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
        row.ColumnDefinitions.Add(new ColumnDefinition());
        var text = new TextBlock { Text = value, TextWrapping = TextWrapping.Wrap };
        Grid.SetColumn(text, 1);
        row.Children.Add(new TextBlock { Text = label, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Right, Margin = new Thickness(0, 0, 14, 0) });
        row.Children.Add(text);
        return row;
    }

    private static StackPanel CreateDrive(StorageDrive drive)
    {
        var track = new Grid { Height = 8, Margin = new Thickness(0, 5, 0, 0) };
        track.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0.001, drive.UsedFraction), GridUnitType.Star) });
        track.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0.001, 1 - drive.UsedFraction), GridUnitType.Star) });
        var background = new Border { CornerRadius = new CornerRadius(4) };
        background.SetResourceReference(Border.BackgroundProperty, "Fill");
        Grid.SetColumnSpan(background, 2);
        var used = new Border { CornerRadius = new CornerRadius(4) };
        used.SetResourceReference(Border.BackgroundProperty, "Accent");
        track.Children.Add(background);
        track.Children.Add(used);

        var panel = new StackPanel { Margin = new Thickness(0, 14, 0, 0) };
        panel.Children.Add(new TextBlock { Text = T($"{drive.Name}: {FileSizeFormatter.Format(drive.FreeBytes)} free of {FileSizeFormatter.Format(drive.TotalBytes)}"), FontSize = 13 });
        panel.Children.Add(track);
        return panel;
    }

    private WrapPanel CreateActions(Action openMore)
    {
        var actions = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 22, 0, 0) };
        actions.Children.Add(PillButton.Create(T("Copy specifications"), CopySpecifications));
        actions.Children.Add(PillButton.Create(T("More information"), openMore));
        return actions;
    }

    private void CopySpecifications()
    {
        try
        {
            Clipboard.SetText(string.Join(Environment.NewLine, GetRows().Select(row => $"{row.Label}: {row.Value}")));
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(this, T("The clipboard is in use by another program. Try again."), T("About this PC"));
        }
    }

    // Firmware keeps part of the memory, so the total is rounded to the installed size.
    private static string FormatMemory(long bytes) => $"{Math.Ceiling(bytes / Math.Pow(1024, 3)):0} GB";

    private static string FormatUptime(TimeSpan uptime) => uptime.TotalDays >= 1
        ? $"{(int)uptime.TotalDays} d {uptime.Hours} h"
        : $"{uptime.Hours} h {uptime.Minutes} min";
}
