using AuraDock.Domain.Common.Languages;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.UseCases.Common.Formatting;

namespace AuraDock.Desktop.Features.TopBar;

internal static class ClockFormatter
{
    public static string Format(DateTime now, TopBarTheme bar) => bar.ShowDate ? $"{FormatDate(now, bar)}  {FormatTime(now, bar)}" : FormatTime(now, bar);

    public static string FormatTime(DateTime now, TopBarTheme bar) => RegionalDisplay.Current.FormatTime(now, bar.ShowSeconds);

    public static string FormatDate(DateTime now, TopBarTheme bar) => bar.DateFormat switch
    {
        BarDate.Day => now.ToString(T("MMM d"), Translator.Culture),
        BarDate.Numbers => RegionalDisplay.Current.FormatDate(now),
        _ => now.ToString(T("ddd, MMM d"), Translator.Culture)
    };
}
