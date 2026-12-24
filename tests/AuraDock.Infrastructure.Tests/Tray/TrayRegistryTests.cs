using System.Buffers.Binary;
using AuraDock.Domain.Windowing;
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

    [Fact]
    public void TellsTheAppWhereItsIconWasClicked()
    {
        var registry = new TrayRegistry(_ => new IconPixels(1, new byte[4]), _ => "cloud");
        registry.Apply(new TrayMessage(TrayAction.Add, 7, 501, 0x2, 0, 1, "", false, 0, Guid.Empty));
        var question = TrayPlaceRequest.TryParse(CreateQuestion(1, 7, 501))!;
        Assert.Null(registry.FindPlace(question));

        registry.SetPlace("7:501", new ScreenRect(3000, 1394, 26, 46));

        var place = registry.FindPlace(question)!.Value;
        Assert.Equal((nint)((1394 << 16) | 3000), question.Answer(place));
        Assert.Equal((nint)((46 << 16) | 26), TrayPlaceRequest.TryParse(CreateQuestion(2, 7, 501))!.Answer(place));
    }

    [Fact]
    public void IgnoresOtherQuestions()
    {
        Assert.Null(TrayPlaceRequest.TryParse(CreateQuestion(3, 7, 501)));
        Assert.Null(TrayPlaceRequest.TryParse(new byte[TrayPlaceRequest.Length]));
    }

    private static byte[] CreateQuestion(uint question, uint window, uint id)
    {
        var data = new byte[TrayPlaceRequest.Length];
        foreach (var (offset, value) in new[] { (0, 0x34753423u), (4, question), (16, window), (20, id) }) BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(offset), value);
        return data;
    }

    private static bool IsNetworkOrSound(string identifier)
    {
        var registry = new TrayRegistry(_ => new IconPixels(1, new byte[4]), _ => "explorer");
        registry.Apply(new TrayMessage(TrayAction.Add, 1, 1, WithIconAndIdentifier, 0, 1, "", false, 0, new Guid(identifier)));
        return registry.GetVisible()[0].IsNetworkOrSound;
    }
}
