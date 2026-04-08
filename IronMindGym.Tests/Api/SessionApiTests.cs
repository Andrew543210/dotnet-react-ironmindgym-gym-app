using System.Net;

namespace IronMindGym.Tests.Api;

public class SessionApiTests
{
    [Fact]
    public async Task ASignedOutClientHasNoSession()
    {
        using var app = new TestApplication();
        using var api = app.Api();

        Assert.Equal(HttpStatusCode.NoContent, (await api.Http.GetAsync("/api/session")).StatusCode);
    }

    [Fact]
    public async Task PlainHttpOnThisComputerGetsASecureTokenToo()
    {
        using var app = new TestApplication();
        using var browser = app.CreateClient(new() { BaseAddress = new Uri("http://localhost") });

        var response = await browser.GetAsync("/api/session/csrf");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("; secure", Assert.Single(response.Headers.GetValues("Set-Cookie")), StringComparison.OrdinalIgnoreCase);
    }
}
