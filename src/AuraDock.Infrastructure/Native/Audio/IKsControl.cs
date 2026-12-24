using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Audio;

[ComImport, Guid("28F54685-06FD-11D2-B27A-00A0C9223196"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IKsControl
{
    void KsProperty(ref StreamProperty property, int propertyLength, nint data, int dataLength, out int returned);
}
