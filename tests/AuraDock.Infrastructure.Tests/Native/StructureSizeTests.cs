using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Common.Configuration;

namespace AuraDock.Infrastructure.Tests.Native;

// Windows reads these by position. A wrong size corrupts memory or makes the call fail without a clear reason.
public sealed class StructureSizeTests
{
    [Theory]
    [InlineData("DeviceMode", 220)]
    [InlineData("DisplayDevice", 840)]
    [InlineData("DisplayPath", 72)]
    [InlineData("DisplayMode64", 64)]
    [InlineData("DisplaySourceName", 84)]
    [InlineData("DisplayTargetName", 420)]
    [InlineData("DisplayColorInfo", 32)]
    [InlineData("DisplayColorState", 24)]
    [InlineData("DisplayScaleInfo", 32)]
    [InlineData("DisplayScaleState", 24)]
    [InlineData("ColorEffect", 100)]
    [InlineData("LayoutProfile", 584)]
    [InlineData("PrintJobInfo", 96)]
    [InlineData("PrinterSummary", 24)]
    [InlineData("KeyAssistance", 24)]
    [InlineData("PropertyKey", 20)]
    [InlineData("PropertyValue", 24)]
    [InlineData("StreamProperty", 24)]
    [InlineData("UserInfo", 184)]
    [InlineData("UserIdentity", 32)]
    [InlineData("StoredCredential", 80)]
    public void HasTheSizeThatWindowsExpects(string name, int size)
    {
        var type = typeof(ConfigurationFolder).Assembly.GetTypes().Single(candidate => candidate.Name == name);

        Assert.Equal(size, Marshal.SizeOf(type));
    }
}
