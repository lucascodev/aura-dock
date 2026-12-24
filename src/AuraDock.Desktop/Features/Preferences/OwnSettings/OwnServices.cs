using AuraDock.UseCases.Computer.Machine;
using AuraDock.UseCases.Computer.Programs;

namespace AuraDock.Desktop.Features.Preferences.OwnSettings;

internal sealed record OwnServices(IStartupApps Startup, IMachineInformationSource Machine, AppUpdateServices Updates, LanguageServices Language, string Folder);
