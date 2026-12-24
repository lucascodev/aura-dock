using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

// DISPLAYCONFIG_MODE_INFO. Windows requires the list, and nothing in it is read.
[StructLayout(LayoutKind.Explicit, Size = 64)]
internal struct DisplayMode64;
