using AuraDock.UseCases.Computer.Appearance;
using AuraDock.UseCases.Computer.Connectivity.Adapters;
using AuraDock.UseCases.Computer.Connectivity.Radios;
using AuraDock.UseCases.Computer.Display;
using AuraDock.UseCases.Computer.ScreenColors;
using AuraDock.UseCases.Computer.Sound;
using AuraDock.UseCases.Media;
using AuraDock.UseCases.Notifications.Quiet;
using AuraDock.UseCases.Shell;

namespace AuraDock.Desktop.Features.Panels.QuickSettings;

internal sealed record QuickSettingsServices(
    INetworkMonitor Network,
    IRadioControl Radios,
    IVolumeControl Volume,
    IBrightnessControl Brightness,
    IColorModeControl ColorMode,
    IMediaControl Media,
    ISystemActions System,
    DoNotDisturb Quiet,
    ScreenColorControl Colors);
