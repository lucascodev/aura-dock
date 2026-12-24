using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Desktop.Features.Preferences.OwnSettings;

internal sealed record AppUpdateServices(UpdateSearch Search, IUpdateInstaller Installer, UpdateNotice Notice);
