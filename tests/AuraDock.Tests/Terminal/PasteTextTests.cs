using AuraDock.UseCases.Terminal.Plugins;

namespace AuraDock.Tests.Terminal;

public sealed class PasteTextTests
{
    [Fact]
    public void RemovesInvisibleKeys() => Assert.Equal("a[201~bcd\te", PasteText.Clean("a\u001b[201~b\u0003c\u009bd\te\r\n"));

    [Fact]
    public void KeepsLinesAndAccents() => Assert.Equal("ação 😀\nfim", PasteText.Clean("ação 😀\r\nfim"));

    [Fact]
    public void SurroundsTheTextForAppsThatUnderstandIt() => Assert.Equal("\u001b[200~a\rb\u001b[201~", PasteText.Encode("a\nb", true));
}
