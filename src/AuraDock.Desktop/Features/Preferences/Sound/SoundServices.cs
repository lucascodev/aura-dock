using AuraDock.UseCases.Computer.Sound;

namespace AuraDock.Desktop.Features.Preferences.Sound;

internal sealed record SoundServices(IVolumeControl Volume, IAudioDevices Devices, IAppVolumes Apps);
