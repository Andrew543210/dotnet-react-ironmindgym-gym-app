using System.Net;

namespace IronMindGym.Tests.Api;

public class HostingTests
{
    [Fact]
    public async Task UnknownApiRoutesAreNotFoundInsteadOfThePage()
    {
        using var app = new TestApplication();
        using var browser = app.Browser();

        Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync("/api/does-not-exist")).StatusCode);
    }
}
