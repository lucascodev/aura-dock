using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Networking;

// The identifier of the adapter cannot be read through late binding, so the order of the members matters here.
[ComImport, Guid("DCB00005-570F-4A9B-8D69-199FDBA5723B"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
internal interface INetworkConnection
{
    [return: MarshalAs(UnmanagedType.IDispatch)] object GetNetwork();
    [return: MarshalAs(UnmanagedType.VariantBool)] bool IsConnectedToInternet();
    [return: MarshalAs(UnmanagedType.VariantBool)] bool IsConnected();
    int GetConnectivity();
    Guid GetConnectionId();
    Guid GetAdapterId();
}
