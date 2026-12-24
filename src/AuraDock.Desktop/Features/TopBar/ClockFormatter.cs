using AuraDock.Domain.Theming.TopBar;
using AuraDock.UseCases.Common.Formatting;

namespace AuraDock.Desktop.Features.TopBar;

internal static class ClockFormatter
{

    public static string Format(DateTime now, TopBarTheme theme)
    {
        var time = RegionalDisplay.Current.FormatTime(now, theme.ShowSeconds);
        return theme.ShowDate ? $"{now.ToString("ddd d 'de' MMM", Cultures.Brazilian)}  {time}" : time;
    }
}
