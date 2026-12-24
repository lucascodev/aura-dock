using System.Runtime.InteropServices;
using AuraDock.UseCases.Computer.Connectivity.Radios;
using Windows.Devices.Radios;

namespace AuraDock.Infrastructure.Computer.Connectivity;

public sealed class RadioControl : IRadioControl
{
    public async Task<IReadOnlyList<RadioSwitch>> GetAsync()
    {
        try
        {
            var radios = await Radio.GetRadiosAsync();
            return radios
                .Where(radio => radio.Kind is RadioKind.WiFi or RadioKind.Bluetooth)
                .Select(radio => new RadioSwitch(radio.Kind == RadioKind.WiFi ? RadioType.Wireless : RadioType.Bluetooth, radio.State == RadioState.On))
                .ToList();
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    public async Task SetAsync(RadioType type, bool isOn)
    {
        try
        {
            if (await Radio.RequestAccessAsync() != RadioAccessStatus.Allowed) return;
            var kind = type == RadioType.Wireless ? RadioKind.WiFi : RadioKind.Bluetooth;
            foreach (var radio in await Radio.GetRadiosAsync())
            {
                if (radio.Kind == kind) await radio.SetStateAsync(isOn ? RadioState.On : RadioState.Off);
            }
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
        }
    }
}
