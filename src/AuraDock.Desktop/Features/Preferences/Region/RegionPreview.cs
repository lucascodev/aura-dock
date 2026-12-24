using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.Domain.Common.Languages;
using AuraDock.UseCases.Common.Formatting;

namespace AuraDock.Desktop.Features.Preferences.Region;

internal sealed class RegionPreview : CardSurface
{
    private const double SampleNumber = 1234.56;
    private readonly TextBlock time = new() { FontSize = 34, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center };
    private readonly TextBlock details = new() { Opacity = 0.7, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 2, 0, 0) };
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(1) };

    public RegionPreview()
    {
        var texts = new StackPanel();
        texts.Children.Add(time);
        texts.Children.Add(details);
        Child = texts;
        Padding = new Thickness(16);

        timer.Tick += (_, _) => Render();
        Loaded += (_, _) =>
        {
            RegionalDisplay.Changed += Render;
            timer.Start();
            Render();
        };
        Unloaded += (_, _) =>
        {
            RegionalDisplay.Changed -= Render;
            timer.Stop();
        };
    }

    private void Render()
    {
        var formats = RegionalDisplay.Current;
        var now = DateTime.Now;
        time.Text = formats.FormatTime(now, true);
        details.Text = $"{now.ToString("dddd", Translator.Culture)}, {formats.FormatDate(now)}  ·  {FormatSample(formats)}";
    }

    private static string FormatSample(DisplayFormats formats)
    {
        var thousand = formats.DecimalSign == "," ? "." : ",";
        return $"1{thousand}{formats.FormatNumber(SampleNumber - 1000, "0.00")}";
    }
}
