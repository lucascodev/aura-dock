using System.Runtime.InteropServices;
using AuraDock.UseCases.Computer.Connectivity.Bluetooth;
using Windows.Devices.Enumeration;

namespace AuraDock.Infrastructure.Computer.Connectivity.Bluetooth;

public sealed class BluetoothDevices : IBluetoothDevices
{
    private const string Classic = "{e0cbf06c-cd8b-4647-bb8a-263b43f0f974}";
    private const string LowEnergy = "{bb7bb05e-5972-42b5-94fc-76eaa7084d49}";
    private const DevicePairingKinds AcceptedKinds =
        DevicePairingKinds.ConfirmOnly | DevicePairingKinds.ConfirmPinMatch | DevicePairingKinds.DisplayPin | DevicePairingKinds.ProvidePin;
    private static readonly TimeSpan AnswerTime = TimeSpan.FromSeconds(12);
    private static readonly TimeSpan CheckInterval = TimeSpan.FromMilliseconds(500);

    public async Task<IReadOnlyList<BluetoothItem>> GetPairedAsync()
    {
        try
        {
            var devices = await DeviceInformation.FindAllAsync(CreateQuery(true), BluetoothItems.Properties, DeviceInformationKind.AssociationEndpoint);
            var links = await Task.Run(BluetoothAudio.FindLinks);
            var audio = devices.Where(device => links.Any(link => IsSame(link, device))).Select(device => device.Name).ToHashSet();
            return BluetoothItems.Create(devices, true).Select(item => item with { CanConnect = audio.Contains(item.Name) }).ToList();
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    public IDisposable Search(Action<IReadOnlyList<BluetoothItem>> changed) =>
        new BluetoothSearch(DeviceInformation.CreateWatcher(CreateQuery(false), BluetoothItems.Properties, DeviceInformationKind.AssociationEndpoint), changed);

    public Task<bool> ConnectAsync(BluetoothItem item) => ChangeLinkAsync(item, true);

    public Task<bool> DisconnectAsync(BluetoothItem item) => ChangeLinkAsync(item, false);

    public async Task<bool> PairAsync(BluetoothItem item, Func<PairingQuestion, Task<string?>> ask)
    {
        var device = await FindAsync(item);
        var pairing = device.Pairing.Custom;
        pairing.PairingRequested += AnswerAsync;
        try
        {
            var result = await pairing.PairAsync(AcceptedKinds, DevicePairingProtectionLevel.Default);
            return result.Status is DevicePairingResultStatus.Paired or DevicePairingResultStatus.AlreadyPaired;
        }
        finally
        {
            pairing.PairingRequested -= AnswerAsync;
        }

        async void AnswerAsync(DeviceInformationCustomPairing sender, DevicePairingRequestedEventArgs request)
        {
            var deferral = request.GetDeferral();
            try
            {
                if (request.PairingKind == DevicePairingKinds.ConfirmOnly)
                {
                    request.Accept();
                    return;
                }
                var asksForCode = request.PairingKind == DevicePairingKinds.ProvidePin;
                var answer = await ask(new PairingQuestion(item.Name, request.Pin ?? "", asksForCode));
                if (answer is null) return;
                if (asksForCode) request.Accept(answer);
                else request.Accept();
            }
            catch (COMException)
            {
                // The device gave up before the answer.
            }
            finally
            {
                deferral.Complete();
            }
        }
    }

    public async Task RemoveAsync(BluetoothItem item)
    {
        var device = await FindAsync(item);
        var result = await device.Pairing.UnpairAsync();
        if (result.Status is not (DeviceUnpairingResultStatus.Unpaired or DeviceUnpairingResultStatus.AlreadyUnpaired)) throw new InvalidOperationException(T("The device could not be removed."));
    }

    private static async Task<bool> ChangeLinkAsync(BluetoothItem item, bool isConnected)
    {
        var device = await FindAsync(item);
        await Task.Run(() =>
        {
            foreach (var link in BluetoothAudio.FindLinks().Where(link => IsSame(link, device))) BluetoothAudio.Request(link, isConnected);
        });

        // Windows accepts the request at once and only then talks to the device.
        for (var waited = TimeSpan.Zero; waited < AnswerTime; waited += CheckInterval)
        {
            var current = await FindAsync(item);
            if (BluetoothItems.Read(current, BluetoothItems.ConnectedProperty) is true == isConnected) return true;
            await Task.Delay(CheckInterval);
        }
        return false;
    }

    private static bool IsSame(BluetoothAudioLink link, DeviceInformation device) =>
        BluetoothItems.Read(device, BluetoothItems.ContainerProperty) is Guid container && container != Guid.Empty && link.Container != Guid.Empty
            ? container == link.Container
            : device.Name.Length > 0 && link.Name.Contains(device.Name, StringComparison.OrdinalIgnoreCase);

    private static async Task<DeviceInformation> FindAsync(BluetoothItem item) =>
        await DeviceInformation.CreateFromIdAsync(item.Id, BluetoothItems.Properties, DeviceInformationKind.AssociationEndpoint);

    private static string CreateQuery(bool isPaired) =>
        $"(System.Devices.Aep.ProtocolId:=\"{Classic}\" OR System.Devices.Aep.ProtocolId:=\"{LowEnergy}\") AND System.Devices.Aep.IsPaired:=System.StructuredQueryType.Boolean#{(isPaired ? "True" : "False")}";
}
