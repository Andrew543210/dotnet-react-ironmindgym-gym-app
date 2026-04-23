using IronMindGym.Data;
using IronMindGym.Models;
using IronMindGym.Services;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Tests.Domain;

public class AchievementServiceTests
{
    private static AchievementService Awards(IronMindDbContext db) => new(db, new AthleteCalendars(db, TimeProvider.System));

    private static int Lift(IronMindDbContext db, KeyLift lift) => db.Exercises.Single(e => e.KeyLift == lift).Id;

    private static int[] Users(IronMindDbContext db) => db.Users.OrderBy(u => u.Id).Select(u => u.Id).ToArray();

    private static async Task<TestApplication> WithAthletes(params string[] others)
    {
        var app = new TestApplication();
        using (var api = app.Api())
            await api.RegisterWithSetup();
        foreach (var username in others)
        {
            using var api = app.Api();
            await api.Register(username);
        }
        return app;
    }

    [Fact]
    public async Task AwardsAreEarnedAtTheirTargetAndStayEarned()
    {
        using var app = await WithAthletes();
        var bench = app.Query(db => Lift(db, KeyLift.BenchPress));
        var workout = await Journal.AddWorkoutAsync(app, DateTime.UtcNow, 40, (bench, 40, 5, 90));

        await app.ExecuteAsync(async db =>
        {
            await Awards(db).AwardEarnedAsync(Users(db)[0], CancellationToken.None);
        });
        Assert.Equal(["BENCH_40", "PROFILE_SETUP", "WORKOUT_001"], Earned(app));

        await app.ExecuteAsync(async db =>
        {
            await db.WorkoutSessions.Where(s => s.Id == workout).ExecuteDeleteAsync();
            await db.PersonalRecords.ExecuteDeleteAsync();
            await Awards(db).AwardEarnedAsync(Users(db)[0], CancellationToken.None);
        });
        Assert.Equal(["BENCH_40", "PROFILE_SETUP", "WORKOUT_001"], Earned(app));
    }

    private static List<string> Earned(TestApplication app) =>
        app.Query(db => db.UserAchievements.Select(a => a.Achievement.Code).ToList()).Order(StringComparer.Ordinal).ToList();
}
