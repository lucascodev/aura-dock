using AuraDock.Domain.Files;

namespace AuraDock.Tests.Files;

public sealed class FolderHistoryTests
{
    [Fact]
    public void GoingSomewhereNewForgetsTheWayForward()
    {
        var history = new FolderHistory("a");
        history.Visit("b");
        history.Visit("c");

        history.GoBack();
        Assert.Equal("b", history.Current);
        Assert.True(history.CanGoForward);

        history.Visit("d");
        Assert.Equal("d", history.Current);
        Assert.False(history.CanGoForward);
    }
}
