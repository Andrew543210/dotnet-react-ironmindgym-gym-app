using System.Net;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace IronMindGym.Tests.Api;

public class HostingTests
{
    [Fact]
    public async Task AFailedRequestKeepsTheSecurityHeaders()
    {
        using var app = new TestApplication();
        using var failing = app.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton<IAntiforgery>(_ => throw new InvalidOperationException("Broken on purpose."))));
        using var browser = failing.CreateClient();

        var response = await browser.GetAsync("/api/session/csrf");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Equal("DENY", Assert.Single(response.Headers.GetValues("X-Frame-Options")));
        Assert.Contains("frame-ancestors 'none'", Assert.Single(response.Headers.GetValues("Content-Security-Policy")), StringComparison.Ordinal);
    }

    [Fact]
    public async Task UnknownApiRoutesAreNotFoundInsteadOfThePage()
    {
        using var app = new TestApplication();
        using var browser = app.Browser();

        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync("/api/does-not-exist")).StatusCode);
    }

    [Theory]
    [InlineData("/api/setup")]
    public async Task PrivateEndpointsAnswerUnauthorizedWithoutASession(string route)
    {
        using var app = new TestApplication();
        using var browser = app.Browser();

        var response = await browser.GetAsync(route);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }
}
