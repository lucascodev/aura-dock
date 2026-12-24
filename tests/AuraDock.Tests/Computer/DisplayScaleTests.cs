using AuraDock.UseCases.Computer.Display;

namespace AuraDock.Tests.Computer;

public sealed class DisplayScaleTests
{
    // Windows counts the steps from the recommended scale, not from 100%.
    [Fact]
    public void ConvertsStepsToPercent()
    {
        var scale = new DisplayScale(-2, 0, 3);

        Assert.Equal(150, scale.Recommended);
        Assert.Equal([100, 125, 150, 175, 200, 225], scale.Options);
        Assert.Equal(-2, scale.GetStep(100));
        Assert.Equal(2, scale.GetStep(200));
    }
}
