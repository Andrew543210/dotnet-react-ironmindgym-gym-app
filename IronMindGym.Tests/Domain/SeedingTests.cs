using IronMindGym.Models;
using IronMindGym.Seed;
using IronMindGym.Services;
using IronMindGym.Tests.Api;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IronMindGym.Tests.Domain;

public class SeedingTests
{
    [Fact]
    public async Task SeedingTwiceKeepsOneConsistentCatalog()
    {
        using var app = new TestApplication();
        await app.ExecuteAsync(async db =>
        {
            var counts = (db.Exercises.Count(), db.Ranks.Count(), db.ResearchItems.Count(), db.Achievements.Count());

            await DataSeeder.SeedAsync(db, CancellationToken.None);

            Assert.Equal(counts, (db.Exercises.Count(), db.Ranks.Count(), db.ResearchItems.Count(), db.Achievements.Count()));
            Assert.Equal(ExerciseCatalogSeeder.Definitions().Count, db.Exercises.Count());
            Assert.Equal(AchievementCatalog.All.Count, db.Achievements.Count());
            Assert.Equal(StrengthRanks.Ladder.Length, db.Ranks.Count());
            Assert.Equal(ReferenceData.ResearchNotes.Length, db.ResearchItems.Count());
            Assert.All(db.ResearchItems.ToList(), r => Assert.StartsWith("https://", r.SourceUrl, StringComparison.Ordinal));
            Assert.Equal("Hamstrings", db.Exercises.Include(e => e.MuscleSubGroup).Single(e => e.Name == "Romanian Deadlift").MuscleSubGroup.Name);
            Assert.Equal(ExerciseType.Timed, db.Exercises.Single(e => e.Name == "Weighted Plank").Type);
            Assert.Equal(
                ["Flat Bench Press", "Deadlift", "Barbell Back Squat"],
                db.Exercises.Where(e => e.KeyLift != null).OrderBy(e => e.KeyLift).Select(e => e.Name).ToList());
            Assert.Equal(ReferenceData.SplitTypes.Select(s => s.Code), db.SplitTypes.OrderBy(s => s.Id).Select(s => s.Code));
            Assert.Equal(ReferenceData.SetTypes.Select(s => s.Code), db.SetTypes.OrderBy(s => s.Id).Select(s => s.Code));
            Assert.Equal(0, db.Users.Count());
        });
    }

    [Fact]
    public async Task ReferenceDataInUseCannotBeDeleted()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.RegisterWithSetup();
        var bench = app.ExerciseId("Flat Bench Press");
        await ApiClient.Ok(await api.Post("/api/workouts", Journal.Workout((bench, 60, 8))));

        app.Query(db =>
        {
            var groupId = db.Exercises.Where(e => e.Id == bench).Select(e => e.MuscleSubGroup.MuscleGroupId).Single();
            var refused = Assert.Throws<PostgresException>(() => db.MuscleGroups.Where(g => g.Id == groupId).ExecuteDelete());
            Assert.Equal(PostgresErrorCodes.RestrictViolation, refused.SqlState);
            Assert.Throws<PostgresException>(() => db.SetTypes.ExecuteDelete());
            Assert.Throws<PostgresException>(() => db.SplitTypes.ExecuteDelete());
            Assert.Throws<PostgresException>(() => db.Achievements.ExecuteDelete());
            Assert.Equal(1, db.WorkoutSessions.Count());
            return true;
        });
    }

    [Theory]
    [InlineData(SplitTypeCode.LegsBackChest, new[] { "Legs", "Back", "Chest" })]
    [InlineData(SplitTypeCode.UpperLower, new[] { "Upper", "Lower" })]
    [InlineData(SplitTypeCode.FullBody, new[] { "Full Body" })]
    public void EverySplitHasItsTrainingDaysInOrder(string split, string[] days)
    {
        using var app = new TestApplication();

        Assert.Equal(days, app.Query(db => db.SplitDays.Where(d => d.SplitType.Code == split).OrderBy(d => d.Position).Select(d => d.Name).ToList()));
    }

    [Fact]
    public async Task ReferenceRowsAddedToTheCatalogReachAnExistingDatabase()
    {
        using var app = new TestApplication();
        await app.ExecuteAsync(async db =>
        {
            db.Exercises.Where(e => e.MuscleSubGroup.Name == "Calves").ExecuteDelete();
            db.MuscleSubGroups.Where(s => s.Name == "Calves").ExecuteDelete();
            db.SplitDays.Where(d => d.Code == "CHEST").ExecuteDelete();
            db.Ranks.Single(a => a.Name == "Iron Squire").MinStrengthCoefficient = 9;
            db.Ranks.Add(new StrengthRank { Name = "Retired Rank", MinStrengthCoefficient = 2 });
            db.SaveChanges();

            await DataSeeder.SeedAsync(db, CancellationToken.None);

            var calves = ExerciseCatalogSeeder.Definitions().Where(d => d.Subgroup == "Calves").Select(d => d.Name).Order().ToList();
            Assert.NotEmpty(calves);
            Assert.Equal(calves, db.Exercises.Where(e => e.MuscleSubGroup.Name == "Calves" && e.MuscleSubGroup.MuscleGroup.Name == "Legs")
                .Select(e => e.Name).Order().ToList());
            Assert.Equal("Литки", db.MuscleSubGroups.Single(s => s.Name == "Calves").NameUk);
            Assert.Equal(3, db.SplitDays.Single(d => d.Code == "CHEST").Position);
            Assert.Equal(2, db.Ranks.Single(a => a.Name == "Iron Squire").MinStrengthCoefficient);
            Assert.Equal(StrengthRanks.Ladder.Select(r => r.Name), db.Ranks.OrderBy(a => a.MinStrengthCoefficient).Select(a => a.Name));
        });
    }

    [Fact]
    public async Task ReferenceDataGetsTheTranslationsItIsMissing()
    {
        using var app = new TestApplication();
        await app.ExecuteAsync(async db =>
        {
            foreach (var exercise in db.Exercises)
                (exercise.NameUk, exercise.DescriptionUk) = (null, null);
            foreach (var group in db.MuscleGroups)
                group.NameUk = null;
            foreach (var setType in db.SetTypes)
                setType.NameUk = null;
            foreach (var rank in db.Ranks)
                rank.NameUk = null;
            db.Exercises.Single(e => e.Name == "Deadlift").Description = "An older English text";
            db.SaveChanges();

            await DataSeeder.SeedAsync(db, CancellationToken.None);

            Assert.Equal(0, db.Exercises.Count(e => e.NameUk == null));
            Assert.Equal("Станова тяга", db.Exercises.Single(e => e.Name == "Deadlift").NameUk);
            var deadlift = ExerciseCatalogSeeder.Definitions().Single(d => d.Name == "Deadlift");
            var stored = db.Exercises.Single(e => e.Name == "Deadlift");
            Assert.Equal((deadlift.Description, deadlift.DescriptionUk), (stored.Description, stored.DescriptionUk));
            Assert.Equal("Груди", db.MuscleGroups.Single(g => g.Name == "Chest").NameUk);
            Assert.Equal("Робочий", db.SetTypes.Single(s => s.Code == SetTypeCode.Working).NameUk);
            Assert.Equal(0, db.Ranks.Count(r => r.NameUk == null));
            Assert.Equal(ExerciseCatalogSeeder.Definitions().Count, db.Exercises.Count());
        });
    }
}
