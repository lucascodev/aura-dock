namespace AuraDock.UseCases.Shell;

public static class WebAddress
{
    // Any other scheme could open a program or a file.
    public static bool IsSafe(string address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
