namespace AuraDock.UseCases.AppUpdates;

public sealed record ReleaseFile(string Address, string Sha256, long Size)
{
    private const string TrustedFolder = "https://github.com/lucascodev/aura-dock/releases/download/";
    private const int HashLength = 64;
    private const long MaximumSize = 500L * 1024 * 1024;

    // The answer comes from the internet and ends in a program that runs, so nothing in it is taken for granted.
    public bool IsTrusted =>
        Uri.TryCreate(Address, UriKind.Absolute, out var uri)
        && uri.AbsoluteUri.StartsWith(TrustedFolder, StringComparison.Ordinal)
        && Sha256.Length == HashLength
        && Sha256.All(char.IsAsciiHexDigit)
        && Size is > 0 and <= MaximumSize;
}
