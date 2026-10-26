using System.Net;
using System.Text;

namespace Services.Pipeline;

/// <summary>A deterministic HTTP boundary: no sockets or internet access.</summary>
public sealed class DemoHttpHandler : HttpMessageHandler
{
    public bool Offline { get; set; }
    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
    public string Json { get; set; } = "{\"id\":1,\"name\":\"Reactive Programming\"}";
    public int Requests { get; private set; }
    public string? LastPath { get; private set; }
    public bool WasDisposed { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Requests++;
        LastPath = request.RequestUri?.AbsolutePath;
        if (Offline)
        {
            throw new HttpRequestException("Simulated offline transport.");
        }
        return Task.FromResult(new HttpResponseMessage(StatusCode)
        {
            Content = new StringContent(Json, Encoding.UTF8, "application/json"),
            RequestMessage = request,
        });
    }
    protected override void Dispose(bool disposing)
    {
        WasDisposed = true;
        base.Dispose(disposing);
    }
}
