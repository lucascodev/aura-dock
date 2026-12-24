using AuraDock.UseCases.Notifications.Quiet;

namespace AuraDock.Tests.Notifications;

internal sealed class QuietModeStub : IQuietMode, IQuietSettingsRepository
{
    public bool IsQuiet { get; private set; }

    public bool? IsOn() => IsQuiet;

    public void Set(bool isOn) => IsQuiet = isOn;

    public QuietSettings Load() => new();

    public void Save(QuietSettings settings)
    {
    }
}
