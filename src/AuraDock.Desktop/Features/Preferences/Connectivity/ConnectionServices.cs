using AuraDock.UseCases.Computer.Connectivity.Adapters;
using AuraDock.UseCases.Computer.Connectivity.Bluetooth;
using AuraDock.UseCases.Computer.Connectivity.Radios;
using AuraDock.UseCases.Computer.Connectivity.Vpn;
using AuraDock.UseCases.Computer.Connectivity.Wireless;

namespace AuraDock.Desktop.Features.Preferences.Connectivity;

internal sealed record ConnectionServices(
    IWirelessNetworks Wireless,
    IBluetoothDevices Bluetooth,
    IVpnConnections Vpn,
    IProxyControl Proxy,
    IRadioControl Radios,
    INetworkAdapters Adapters,
    INetworkDetailsSource Details);
