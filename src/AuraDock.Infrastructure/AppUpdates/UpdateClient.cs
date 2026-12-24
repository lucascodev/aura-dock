using System.Net.Http.Headers;

namespace AuraDock.Infrastructure.AppUpdates;

// The only part of the app that uses the internet.
public static class UpdateClient
{
    public static HttpClient Create()
    {
        var client = new HttpClient(new SocketsHttpHandler { UseCookies = false });
        // GitHub refuses requests without a name.
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("AuraDock", null));
        return client;
    }
}
