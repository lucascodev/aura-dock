using AuraDock.UseCases.Computer.Machine;
using AuraDock.UseCases.Computer.Updates;

namespace AuraDock.Desktop.Features.Preferences.Updates;

internal sealed record UpdateServices(ISystemUpdates Updates, IUpdatePause Pause, IMachineInformationSource Machine);
