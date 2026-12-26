using System.Net;
using IronMindGym.Hosting;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace IronMindGym.Tests.Api;

public sealed class HostingTests : IDisposable
{
    private readonly string webRoot = Directory.CreateTempSubdirectory("ironmind-client-").FullName;

    public HostingTests()
    {
        File.WriteAllText(Path.Combine(webRoot, "index.html"), """
            <html>
              <head>
                <meta name="description" content="Built page" />
                <title>Built page</title>
              </head>
              <body><div id="root"></div></body>
            </html>
            """);
        Directory.CreateDirectory(Path.Combine(webRoot, "assets"));
        File.WriteAllText(Path.Combine(webRoot, "assets", "index-abc123.js"), "console.log('client');");
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/login")]
    [InlineData("/workouts/42")]
    public async Task ClientRoutesServeTheReactAppToEveryone(string route)
    {
        using var app = new TestApplication(webRoot);
        using var browser = app.Browser();

        var response = await browser.GetAsync(route);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("id=\"root\"", await response.Content.ReadAsStringAsync());
        Assert.True(response.Headers.CacheControl?.NoCache);
    }

    [Theory]
    [InlineData("/", "/login", "IronMind — training journal")]
    [InlineData("/login", "/login", "IronMind — training journal")]
    [InlineData("/register", "/register", "Create an account · IronMind")]
    public async Task PublicPagesAreDescribedToSearchEnginesAndLinkPreviews(string route, string canonical, string title)
    {
        using var app = new TestApplication(webRoot);
        using var browser = app.Browser();

        var response = await browser.GetAsync(route);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal($"<https://localhost{canonical}>; rel=\"canonical\"", Assert.Single(response.Headers.GetValues("Link")));
        Assert.False(response.Headers.Contains("X-Robots-Tag"));
        Assert.Contains($"<title>{title}</title>", html);
        Assert.Contains($"<meta property=\"og:url\" content=\"https://localhost{canonical}\" />", html);
        Assert.Contains("<meta property=\"og:image\" content=\"https://localhost/images/share.jpg\" />", html);
        Assert.DoesNotContain("Built page", html);
    }

    [Theory]
    [InlineData("/workouts/42")]
    [InlineData("/api/goals")]
    public async Task PagesAndAnswersOfAnAthleteStayOutOfSearch(string route)
    {
        using var app = new TestApplication(webRoot);
        using var browser = app.Browser();

        Assert.Equal("noindex", Assert.Single((await browser.GetAsync(route)).Headers.GetValues("X-Robots-Tag")));
    }

    [Fact]
    public async Task BundlesAreCachedForeverAndPagesCarrySecurityHeaders()
    {
        using var app = new TestApplication(webRoot);
        using var browser = app.Browser();

        var bundle = await browser.GetAsync("/assets/index-abc123.js");

        Assert.Equal(HttpStatusCode.OK, bundle.StatusCode);
        Assert.Equal("public, max-age=31536000, immutable", bundle.Headers.CacheControl?.ToString());
        Assert.Equal("nosniff", Assert.Single(bundle.Headers.GetValues("X-Content-Type-Options")));
        Assert.Equal("DENY", Assert.Single(bundle.Headers.GetValues("X-Frame-Options")));
        Assert.Equal("strict-origin-when-cross-origin", Assert.Single(bundle.Headers.GetValues("Referrer-Policy")));
        var policy = Assert.Single(bundle.Headers.GetValues("Content-Security-Policy"));
        Assert.Contains("script-src 'self'", policy, StringComparison.Ordinal);
        Assert.Contains("frame-ancestors 'none'", policy, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AFailedRequestKeepsTheSecurityHeaders()
    {
        using var app = new TestApplication(webRoot);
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
    public void AProxyAddressThatCannotBeReadStopsTheStart()
    {
        using var app = new TestApplication();
        using var misconfigured = app.WithWebHostBuilder(builder => builder.UseSetting("ReverseProxy:KnownProxy", "proxy.internal"));

        var refusal = Assert.Throws<InvalidOperationException>(() => misconfigured.CreateClient());

        Assert.Contains("ReverseProxy:KnownProxy", refusal.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("172.28.0.2", "https")]
    [InlineData("172.28.0.3", "http")]
    public async Task OnlyTheKnownProxySaysHowAVisitorIsConnected(string sender, string scheme)
    {
        using var app = new TestApplication(webRoot);
        using var proxied = app.WithWebHostBuilder(builder => builder.UseSetting("ReverseProxy:KnownProxy", "172.28.0.2"));

        var answer = await proxied.Server.SendAsync(context =>
        {
            context.Connection.RemoteIpAddress = IPAddress.Parse(sender);
            context.Request.Method = HttpMethods.Get;
            context.Request.Scheme = "http";
            context.Request.Host = new HostString("localhost");
            context.Request.Path = "/login";
            context.Request.Headers["X-Forwarded-For"] = "203.0.113.7";
            context.Request.Headers["X-Forwarded-Proto"] = "https";
        });

        Assert.Equal($"<{scheme}://localhost/login>; rel=\"canonical\"", answer.Response.Headers.Link.ToString());
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("*", null)]
    [InlineData("ironmind.app;*", null)]
    [InlineData(" ironmind.app ; localhost", "ironmind.app")]
    [InlineData("*.ironmind.app;gym.example.com", "gym.example.com")]
    [InlineData("*.ironmind.app", "health.ironmind.app")]
    public void TheHealthProbePresentsAnAllowedHost(string? allowedHosts, string? host) =>
        Assert.Equal(host, HealthProbe.HostFor(allowedHosts));

    [Fact]
    public async Task TheHealthEndpointReportsTheDatabaseWithoutASession()
    {
        using var app = new TestApplication(webRoot);
        using var browser = app.Browser();

        var response = await browser.GetAsync("/healthz");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("/api/does-not-exist")]
    [InlineData("/assets/index-of-an-old-release.js")]
    [InlineData("/apple-touch-icon.png")]
    public async Task UnknownApiRoutesAndMissingFilesAreNotFoundInsteadOfThePage(string route)
    {
        using var app = new TestApplication(webRoot);
        using var browser = app.Browser();

        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync(route)).StatusCode);
    }

    [Theory]
    [InlineData("/api/setup")]
    [InlineData("/api/dashboard")]
    [InlineData("/api/workouts")]
    [InlineData("/api/workouts/previous-set?exerciseId=1")]
    [InlineData("/api/progress")]
    [InlineData("/api/nutrition")]
    [InlineData("/api/statistics")]
    [InlineData("/api/awards")]
    [InlineData("/api/exercises")]
    [InlineData("/api/goals")]
    [InlineData("/api/friends")]
    [InlineData("/api/profile")]
    [InlineData("/api/profile/export")]
    public async Task PrivateEndpointsAnswerUnauthorizedWithoutASession(string route)
    {
        using var app = new TestApplication();
        using var browser = app.Browser();

        var response = await browser.GetAsync(route);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    public void Dispose() => Directory.Delete(webRoot, recursive: true);
}
