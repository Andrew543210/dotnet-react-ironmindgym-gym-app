namespace IronMindGym.Tests.Api;

// PostgreSQL text cannot hold the NUL character, which JSON and a query string can carry.
public class UnstorableTextTests
{
    private const string Message = "The text contains a character that cannot be stored.";

    [Fact]
    public async Task ANulCharacterInATextIsRefusedAsInvalidInput()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.Register();

        var goal = await api.Post("/api/goals", new { title = "Bench\0press", deadline = ApiClient.Iso(DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(2)) });
        var search = await api.Http.GetAsync("/api/friends?search=%00");
        var login = await api.Post("/api/session/login", new { email = "a\0b@example.com", password = ApiClient.Password });

        foreach (var response in new[] { goal, search, login })
            Assert.Equal([Message], await ApiClient.Errors(response));
        Assert.Equal(0, app.Query(db => db.UserGoals.Count()));
    }
}
