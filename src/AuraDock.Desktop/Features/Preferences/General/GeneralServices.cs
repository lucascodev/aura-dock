using AuraDock.UseCases.Computer.Machine;

namespace AuraDock.Desktop.Features.Preferences.General;

internal sealed record GeneralServices(IMachineInformationSource Machine, ISystemMaintenance Maintenance);
