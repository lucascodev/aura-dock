using System.Net;

namespace AuraDock.Infrastructure.Tests.AppUpdates;

// Answers in the place of the internet.
internal sealed class AnswerStub(HttpStatusCode status, byte[] content) : HttpMessageHandler
{
    public int RequestCount { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequestCount++;
        return Task.FromResult(new HttpResponseMessage(status) { Content = new ByteArrayContent(content) });
    }
}
