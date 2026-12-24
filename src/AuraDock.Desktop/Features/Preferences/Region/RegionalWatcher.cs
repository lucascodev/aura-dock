using System.Windows.Threading;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Region;
using Microsoft.Win32;

namespace AuraDock.Desktop.Features.Preferences.Region;

// Follows changes made here and also in the settings of Windows.
internal sealed class RegionalWatcher(IRegionalFormats formats, Dispatcher dispatcher) : IDisposable
{
    public void Start()
    {
        formats.Changed += OnChanged;
        SystemEvents.TimeChanged += OnTimeChanged;
        SystemEvents.UserPreferenceChanged += OnPreferenceChanged;
        Update();
    }

    public void Dispose()
    {
        formats.Changed -= OnChanged;
        SystemEvents.TimeChanged -= OnTimeChanged;
        SystemEvents.UserPreferenceChanged -= OnPreferenceChanged;
    }

    private void OnTimeChanged(object? sender, EventArgs arguments) => OnChanged();

    private void OnPreferenceChanged(object sender, UserPreferenceChangedEventArgs arguments)
    {
        if (arguments.Category == UserPreferenceCategory.Locale) OnChanged();
    }

    private void OnChanged() => dispatcher.BeginInvoke(Update);

    private void Update()
    {
        // .NET remembers the time zone from when the app started.
        TimeZoneInfo.ClearCachedData();
        RegionalDisplay.Update(DisplayFormats.Read(formats));
    }
}
