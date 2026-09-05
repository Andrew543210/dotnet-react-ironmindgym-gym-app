using IronMindGym.Contracts;

namespace IronMindGym.Tests.Api;

public class ProfileApiTests
{
    [Fact]
    public async Task OverviewShowsTheAccountTheBodyAndTheRank()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.RegisterWithSetup();
        var today = ApiClient.Today;

        var profile = await api.Get<ProfileOverview>("/api/profile");

        Assert.Equal(("athlete", "athlete@example.com", 24), (profile.Username, profile.Email, profile.Age));
        Assert.Equal((80.0, 180.0), (profile.WeightKg!.Value, profile.HeightCm!.Value));
        Assert.Equal((60.0, 80.0, 100.0), (profile.BenchPressKg!.Value, profile.SquatKg!.Value, profile.DeadliftKg!.Value));
        Assert.Equal(3, profile.StrengthCoefficient);
        Assert.Equal("Gym Centurion", profile.RankName);
        Assert.Equal(today, profile.WeighedOn);
        Assert.Equal([80], profile.WeightHistory.Select(w => w.ValueKg));
        Assert.Contains(profile.Achievements, a => a.Name == "Fully Set");
    }
}
