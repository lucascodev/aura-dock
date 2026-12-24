using AuraDock.UseCases.Computer.Display;

namespace AuraDock.Desktop.Features.Preferences.Display;

internal sealed record DisplayServices(IDisplayModes Modes, IBrightnessControl Brightness, IMonitors Monitors);
