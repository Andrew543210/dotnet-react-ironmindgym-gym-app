using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Models;
using IronMindGym.Services;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Tests.Domain;

public class WorkoutRecordTests
{
    private static WorkoutLoggingService Logging(IronMindDbContext db) =>
        new(db, TimeProvider.System, new PersonalRecordService(db));

    private static Task<int> SaveAsync(TestApplication app, params (int Exercise, double Weight, int Reps, int Duration)[] sets) => app.QueryAsync(db =>
        Logging(db).SaveAsync(db.Users.Single().Id, new SaveWorkoutRequest
        {
            DurationMinutes = 45,
            Sets = sets.Select(s => new WorkoutSetInput
            {
                ExerciseId = s.Exercise,
                SetTypeId = db.SetTypes.Single(t => t.Code == SetTypeCode.Working).Id,
                WeightKg = s.Weight,
                Reps = s.Reps,
                DurationSeconds = s.Duration,
                Intensity = 5
            }).ToList()
        }, CancellationToken.None));

    private static WorkoutSession Load(IronMindDbContext db, int id) => db.WorkoutSessions
        .Include(s => s.PerformedExercises).ThenInclude(p => p.Exercise)
        .Include(s => s.PerformedExercises).ThenInclude(p => p.Sets)
        .Single(s => s.Id == id);

    private static async Task<TestApplication> WithAthlete()
    {
        var app = new TestApplication();
        using var api = app.Api();
        await api.Register();
        return app;
    }

    [Fact]
    public async Task ACircuitKeepsItsOrderAndCountsEachExerciseOncePerWorkout()
    {
        using var app = await WithAthlete();
        var ids = app.Query(db => db.Exercises.Where(e => e.Type == ExerciseType.StrengthTraining).OrderBy(e => e.Id).Take(2).Select(e => e.Id).ToArray());

        var id = await SaveAsync(app, (ids[0], 20, 8, 0), (ids[1], 30, 10, 0), (ids[0], 25, 6, 0), (ids[1], 35, 8, 0));

        await app.ExecuteAsync(async db =>
        {
            var blocks = Load(db, id).PerformedExercises.OrderBy(p => p.OrderInWorkout).ToList();
            Assert.Equal([ids[0], ids[1], ids[0], ids[1]], blocks.Select(p => p.ExerciseId));
            Assert.Equal([1, 1, 2, 2], blocks.SelectMany(p => p.Sets).Select(s => s.SetNumber));
            Assert.Equal(2, db.PersonalRecords.Count());
        });
    }
}
