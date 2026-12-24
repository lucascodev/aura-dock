using AuraDock.Domain.Common.Languages;
using AuraDock.UseCases.Common.Formatting;

namespace AuraDock.UseCases.Notifications;

public static class NotificationTimeFormatter
{

    public static string Format(DateTime receivedAt, DateTime now)
    {
        var age = now - receivedAt;
        if (age.TotalMinutes < 1) return T("now");
        if (age.TotalHours < 1) return T($"{(int)age.TotalMinutes} min ago");
        var time = RegionalDisplay.Current.FormatTime(receivedAt);
        if (receivedAt.Date == now.Date) return time;
        return receivedAt.Date == now.Date.AddDays(-1) ? T($"yesterday, {time}") : $"{receivedAt.ToString(T("MMM d"), Translator.Culture)}, {time}";
    }
}
