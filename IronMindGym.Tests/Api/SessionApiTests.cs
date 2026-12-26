using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IronMindGym.Contracts;
using IronMindGym.Hosting;
using IronMindGym.Security;
using IronMindGym.Tests.Domain;
using Microsoft.EntityFrameworkCore;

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
    public async Task RegistrationSignsInAndUsesTheAthletesCalendar()
    {
        using var app = new TestApplication();
        // Late on the day Kyiv moved to summer time, it is already the next day there.
        app.Clock.Set(new DateTimeOffset(2026, 3, 29, 21, 30, 0, TimeSpan.Zero));
        using var api = app.Api();

        await api.Register(timeZone: "Europe/Kyiv");

        var session = await api.Get<SessionResponse>("/api/session");
        Assert.Equal("athlete", session.Username);
        Assert.Equal("Europe/Kyiv", session.TimeZone);
        Assert.False(session.SetupComplete);
        await ApiClient.Ok(await api.Post("/api/setup", new { weightKg = 80, heightCm = 180, workoutsPerWeek = 3, splitTypeId = 1 }));
        Assert.Equal(new DateOnly(2026, 3, 30), app.Query(db => db.WeightLogs.Single().Date));
    }

    [Fact]
    public async Task ChangesWithoutTheCsrfHeaderAreRejected()
    {
        using var app = new TestApplication();
        using var api = app.Api();

        var anonymous = await api.Http.PostAsJsonAsync("/api/session/register", new { username = "athlete" });
        Assert.Equal(HttpStatusCode.BadRequest, anonymous.StatusCode);
        await api.Register();
        var signedIn = await api.Http.PostAsync("/api/session/logout", null);
        Assert.Equal(HttpStatusCode.BadRequest, signedIn.StatusCode);
        var problem = await signedIn.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(CsrfProtection.ProblemType, problem.GetProperty("type").GetString());
        Assert.Equal("athlete", (await api.Get<SessionResponse>("/api/session")).Username);
    }

    [Fact]
    public async Task CaseVariantsOfAnEmailCannotRegisterTwice()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.Register();

        using var other = app.Api();
        var response = await other.Post("/api/session/register", new
        {
            username = "another",
            email = "ATHLETE@EXAMPLE.COM",
            age = 24,
            password = ApiClient.Password,
            confirmPassword = ApiClient.Password
        });

        Assert.Contains("A user with this email already exists.", await ApiClient.Errors(response));
        Assert.Equal("athlete@example.com", app.Query(db => db.Users.Single().Email));
    }

    [Fact]
    public async Task RegistrationNeedsAnAgeAndAPasswordThatIsHardToGuess()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        Task<HttpResponseMessage> Register(int? age, string password) =>
            api.Post("/api/session/register", new { username = "athlete", email = "athlete@example.com", age, password, confirmPassword = password });

        Assert.Equal(["Enter your age."], await ApiClient.Errors(await Register(null, ApiClient.Password)));
        Assert.Equal(["This password is easy to guess. Choose a less common one."], await ApiClient.Errors(await Register(24, "QwertyUIOP")));
        Assert.Equal(0, app.Query(db => db.Users.Count()));
    }

    [Fact]
    public async Task TheSessionAndCsrfCookiesStayOnThisHostAndOutOfScripts()
    {
        using var app = new TestApplication();
        using var api = app.Api();

        var csrf = Assert.Single((await api.Http.GetAsync("/api/session/csrf")).Headers.GetValues("Set-Cookie"));
        var registered = await api.Post("/api/session/register", new
        {
            username = "athlete",
            email = "athlete@example.com",
            age = 24,
            password = ApiClient.Password,
            confirmPassword = ApiClient.Password
        });
        var session = Assert.Single(registered.Headers.GetValues("Set-Cookie"), cookie => cookie.StartsWith("__Host-ironmind=", StringComparison.Ordinal));

        Assert.StartsWith("__Host-ironmind-csrf=", csrf, StringComparison.Ordinal);
        foreach (var cookie in new[] { csrf, session })
        {
            Assert.Contains("; path=/;", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("; secure", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("; httponly", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("; samesite=", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("domain=", cookie, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OnlyARememberedSessionOutlivesTheBrowser(bool rememberMe)
    {
        using var app = new TestApplication();
        using var phone = app.Api();
        using var computer = app.Api();
        await phone.Register();

        var response = await computer.Post("/api/session/login", new { email = "athlete@example.com", password = ApiClient.Password, rememberMe });
        var session = Assert.Single(response.Headers.GetValues("Set-Cookie"), cookie => cookie.StartsWith("__Host-ironmind=", StringComparison.Ordinal));

        Assert.Equal(rememberMe, session.Contains("; expires=", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task TheCsrfTokenNamesTheAccountItIsFor()
    {
        using var app = new TestApplication();
        using var api = app.Api();

        Assert.Null((await api.Get<CsrfTokenResponse>("/api/session/csrf")).UserId);
        await api.Register();
        Assert.Equal(app.UserId("athlete"), (await api.Get<CsrfTokenResponse>("/api/session/csrf")).UserId);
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

    [Fact]
    public async Task WrongPasswordIsRejectedAndSignOutEndsTheSession()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.Register();
        await api.Post("/api/session/logout");

        var wrong = await api.Post("/api/session/login", new { email = "athlete@example.com", password = "WrongPassword123!" });
        Assert.Contains("Invalid email or password.", await ApiClient.Errors(wrong));

        await api.SignIn("Athlete@Example.com");
        Assert.Equal("athlete", (await api.Get<SessionResponse>("/api/session")).Username);
        await ApiClient.Ok(await api.Post("/api/session/logout"));
        Assert.Equal(HttpStatusCode.NoContent, (await api.Http.GetAsync("/api/session")).StatusCode);
    }

    [Fact]
    public async Task SigningInStoresAnOutdatedHashWithTheCurrentSettings()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.Register();
        await api.Post("/api/session/logout");
        var outdated = PasswordHashTests.OlderHash(ApiClient.Password);
        app.Query(db => db.Users.ExecuteUpdate(u => u.SetProperty(x => x.PasswordHash, outdated)));

        await api.SignIn("athlete@example.com");

        var stored = app.Query(db => db.Users.Single().PasswordHash);
        Assert.NotEqual(outdated, stored);
        Assert.Equal(PasswordCheck.Valid, PasswordHashUtility.Check(ApiClient.Password, stored));
    }

    [Fact]
    public async Task SignInAttemptsAreRateLimited()
    {
        using var app = new TestApplication();
        using var api = app.Api();

        var statuses = new List<HttpStatusCode>();
        for (var attempt = 0; attempt < 11; attempt++)
        {
            var response = await api.Post("/api/session/login", new { email = "nobody@example.com", password = "WrongPassword123!" });
            statuses.Add(response.StatusCode);
        }

        Assert.All(statuses.Take(10), status => Assert.Equal(HttpStatusCode.BadRequest, status));
        Assert.Equal(HttpStatusCode.TooManyRequests, statuses[10]);
    }

    [Fact]
    public async Task SetupIsSavedOnceAndCompletesTheSession()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.Register();
        var form = await api.Get<SetupFormResponse>("/api/setup");
        Assert.NotEmpty(form.SplitTypes);
        Assert.False(form.AlreadyCompleted);

        var invalid = await api.Post("/api/setup", new { weightKg = 80, heightCm = 180, workoutsPerWeek = 3, splitTypeId = 9999 });
        Assert.Contains("Choose a valid training split.", await ApiClient.Errors(invalid));
        var setup = new { weightKg = 80.5, heightCm = 180, benchPressKg = 60, squatKg = 80, deadliftKg = 100, workoutsPerWeek = 3, splitTypeId = form.SplitTypes[0].Id };
        await ApiClient.Ok(await api.Post("/api/setup", setup));
        await ApiClient.Ok(await api.Post("/api/setup", setup));

        Assert.True((await api.Get<SessionResponse>("/api/session")).SetupComplete);
        Assert.Equal((80.5, 180.0), app.Query(db => (db.WeightLogs.Single().ValueKg, db.Profiles.Single().HeightCm!.Value)));
        Assert.Equal(1, app.Query(db => db.WorkoutPlans.Count()));
    }
}
