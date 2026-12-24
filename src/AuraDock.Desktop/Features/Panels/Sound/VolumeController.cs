using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Sound;

namespace AuraDock.Desktop.Features.Panels.Sound;

internal sealed class VolumeController(VolumeWheel wheel)
{
    private VolumeDisplay? display;

    public void Turn(int steps, ShellTheme theme) => Show(wheel.Turn(steps), theme);

    public void ToggleMute(ShellTheme theme) => Show(wheel.ToggleMute(), theme);

    private void Show(double? level, ShellTheme theme)
    {
        if (level is not { } value) return;
        if (display is null)
        {
            display = new VolumeDisplay(theme);
            display.Closed += (_, _) => display = null;
        }
        display.ShowLevel(value);
    }
}
