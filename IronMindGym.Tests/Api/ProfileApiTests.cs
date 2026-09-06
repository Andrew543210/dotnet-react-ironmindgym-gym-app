using IronMindGym.Contracts;

namespace IronMindGym.Tests.Api;

public class ProfileApiTests
{
    [Fact]
    public async Task OverviewShowsTheAccountBodyRankAndWeighIns()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.RegisterWithSetup();
        var today = ApiClient.Today;
        await ApiClient.Ok(await api.Put($"/api/profile/weights/{ApiClient.Iso(today.AddDays(-1))}", new { weightKg = 79.5 }));

        var profile = await api.Get<ProfileOverview>("/api/profile");

        Assert.Equal(("athlete", "athlete@example.com", 24), (profile.Username, profile.Email, profile.Age));
        Assert.Equal((80.0, 180.0), (profile.WeightKg!.Value, profile.HeightCm!.Value));
        Assert.Equal((60.0, 80.0, 100.0), (profile.BenchPressKg!.Value, profile.SquatKg!.Value, profile.DeadliftKg!.Value));
        Assert.Equal(3, profile.StrengthCoefficient);
        Assert.Equal("Gym Centurion", profile.RankName);
        Assert.Equal(today, profile.WeighedOn);
        Assert.Equal([80, 79.5], profile.WeightHistory.Select(w => w.ValueKg));
        Assert.Contains(profile.Achievements, a => a.Name == "Fully Set");
    }

    [Fact]
    public async Task WeighInsNeedACompletedProfileARealDayAndAPlausibleWeight()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.Register();
        var today = ApiClient.Today;

        Assert.Contains("Complete your profile first.", await ApiClient.Errors(await api.Put($"/api/profile/weights/{ApiClient.Iso(today)}", new { weightKg = 80 })));
        await ApiClient.Ok(await api.Post("/api/setup", new { weightKg = 80, heightCm = 180, benchPressKg = 0, squatKg = 0, deadliftKg = 0, workoutsPerWeek = 3, splitTypeId = 1 }));
        Assert.Contains("Choose a date within the last five years, up to today.", await ApiClient.Errors(await api.Put($"/api/profile/weights/{ApiClient.Iso(today.AddDays(1))}", new { weightKg = 80 })));
        Assert.Contains("Enter a weight between 30 and 250 kg.", await ApiClient.Errors(await api.Put($"/api/profile/weights/{ApiClient.Iso(today)}", new { weightKg = 500 })));

        await ApiClient.Ok(await api.Put($"/api/profile/weights/{ApiClient.Iso(today.AddDays(-2))}", new { weightKg = 80 }));
        await ApiClient.Ok(await api.Put($"/api/profile/weights/{ApiClient.Iso(today.AddDays(-2))}", new { weightKg = 79 }));
        Assert.Equal(79, app.Query(db => db.WeightLogs.Single(w => w.Date == today.AddDays(-2))).ValueKg);
    }
}
