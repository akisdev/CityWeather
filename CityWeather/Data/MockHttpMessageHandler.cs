using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Minimal mock handler to fake HTTP responses for HttpClient.
/// </summary>
public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpResponseMessage _response;

    public MockHttpMessageHandler(HttpResponseMessage response)
    {
        _response = response;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Always return the predefined response
        return Task.FromResult(_response);
    }
}