using IronMindGym.Contracts;

namespace IronMindGym.Tests.Api;

public class StatisticsApiTests
{
    [Fact]
    public async Task RecordsAreGroupedByMuscleAndTranslated()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.Register();
        var bench = app.ExerciseId("Flat Bench Press");
        var squat = app.ExerciseId("Barbell Back Squat");
        await ApiClient.Ok(await api.Post("/api/workouts", Journal.Workout((bench, 80, 5), (squat, 110, 5))));

        var records = await api.Get<List<PersonalRecordItem>>("/api/statistics/records");
        api.Http.DefaultRequestHeaders.AcceptLanguage.ParseAdd("uk");
        var translated = await api.Get<List<PersonalRecordItem>>("/api/statistics/records");

        Assert.Equal(["Chest", "Legs"], records.Select(r => r.MuscleGroupName));
        Assert.Equal((80.0, 110.0), (records[0].MaxWeightKg, records[1].MaxWeightKg));
        Assert.Contains(translated, r => r.ExerciseName == "Жим штанги лежачи");
    }
}
