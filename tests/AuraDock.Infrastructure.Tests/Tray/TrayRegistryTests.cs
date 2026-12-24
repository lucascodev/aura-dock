using AuraDock.Infrastructure.Tray;
using AuraDock.Infrastructure.Tray.Messages;
using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.Infrastructure.Tests.Tray;

public sealed class TrayRegistryTests
{
    private const uint WithIconAndIdentifier = 0x2 | 0x20;

    [Fact]
    public void RecognizesTheSoundAndTheNetworkOfWindows()
    {
        Assert.True(IsNetworkOrSound("7820ae73-23e3-4229-82c1-e41cb67d5b9c"));
        Assert.True(IsNetworkOrSound("7820ae74-23e3-4229-82c1-e41cb67d5b9c"));
        // Safely remove hardware.
        Assert.False(IsNetworkOrSound("7820ae78-23e3-4229-82c1-e41cb67d5b9c"));
    }

    private static bool IsNetworkOrSound(string identifier)
    {
        var registry = new TrayRegistry(_ => new IconPixels(1, new byte[4]), _ => "explorer");
        registry.Apply(new TrayMessage(TrayAction.Add, 1, 1, WithIconAndIdentifier, 0, 1, "", false, 0, new Guid(identifier)));
        return registry.GetVisible()[0].IsNetworkOrSound;
    }
}
