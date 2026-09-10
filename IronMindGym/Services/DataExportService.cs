using IronMindGym.Contracts;
using IronMindGym.Data;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class DataExportService(IronMindDbContext db, TimeProvider clock)
{
    public async Task<DataExport> BuildAsync(int userId, CancellationToken cancellationToken) => new(
        clock.UtcNow(),
        await db.Users.Where(u => u.Id == userId)
            .Select(u => new ExportedAccount(u.Username, u.Email, u.Profile == null ? 0 : u.Profile.Age, u.Profile == null ? null : u.Profile.HeightCm, u.Profile == null ? null : u.Profile.TimeZone))
            .SingleAsync(cancellationToken),
        await db.Profiles.Where(p => p.UserId == userId)
            .Select(p => new ExportedTargets(p.EnergyEquation, p.CalorieTarget, p.ProteinTarget, p.FatTarget, p.CarbsTarget)).SingleOrDefaultAsync(cancellationToken),
        await db.WorkoutPlans.Where(p => p.UserId == userId).Select(p => new ExportedPlan(p.SplitType.Name, p.WorkoutsPerWeek)).SingleOrDefaultAsync(cancellationToken),
        await db.InitialBenchmarks.Where(b => b.UserId == userId)
            .Select(b => new ExportedLifts(b.BenchPressKg, b.SquatKg, b.DeadliftKg)).SingleOrDefaultAsync(cancellationToken),
        await db.WeightLogs.Where(w => w.UserId == userId).OrderBy(w => w.Date).Select(w => new ExportedWeighIn(w.Date, w.ValueKg)).ToListAsync(cancellationToken),
        await db.DailyNutritions.Where(n => n.UserId == userId).OrderBy(n => n.Date)
            .Select(n => new ExportedNutritionDay(n.Date, n.CaloriesKcal, n.ProteinG, n.FatG, n.CarbsG)).ToListAsync(cancellationToken),
        await db.WorkoutSessions.Where(w => w.UserId == userId).OrderBy(w => w.SessionDate).Select(w => new ExportedWorkout(
            w.SplitDay == null ? WorkoutNames.GeneralDayName : w.SplitDay.WorkoutName,
            w.SessionDate,
            w.DurationMinutes,
            w.Rating,
            w.Notes,
            w.PerformedExercises.OrderBy(e => e.OrderInWorkout).Select(e => new ExportedExercise(
                e.Exercise.Name,
                e.Sets.OrderBy(s => s.SetNumber)
                    .Select(s => new ExportedSet(s.SetNumber, s.SetType.Name, s.WeightKg, s.Reps, s.DurationSeconds, s.Intensity, s.RestSeconds))
                    .ToList())).ToList())).ToListAsync(cancellationToken),
        await db.ExerciseProgress.Where(p => p.UserId == userId).OrderBy(p => p.Exercise.Name).Select(p => new ExportedProgress(
            p.Exercise.Name, p.InitialWeightKg, p.CurrentWeightKg, p.InitialReps, p.CurrentReps,
            p.InitialDurationSeconds, p.CurrentDurationSeconds, p.InitialIntensity, p.CurrentIntensity)).ToListAsync(cancellationToken),
        await db.UserGoals.Where(g => g.UserId == userId).OrderBy(g => g.Deadline)
            .Select(g => new ExportedGoal(g.Title, g.Deadline, g.IsCompleted)).ToListAsync(cancellationToken),
        await db.FriendComments.Where(c => c.AuthorId == userId).OrderBy(c => c.CreatedAt)
            .Select(c => new ExportedComment(c.CreatedAt, c.Text)).ToListAsync(cancellationToken));
}
