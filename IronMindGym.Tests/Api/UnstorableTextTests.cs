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

        var login = await api.Post("/api/session/login", new { email = "a\0b@example.com", password = ApiClient.Password });

        Assert.Equal([Message], await ApiClient.Errors(login));
    }
}
