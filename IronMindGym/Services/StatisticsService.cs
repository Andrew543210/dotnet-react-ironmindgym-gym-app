using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Localization;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class StatisticsService(IronMindDbContext db, AthleteCalendars calendars)
{
    private sealed record SessionTotals(int Count, int Minutes, DateTime First, int WeekCount, int WeekMinutes);

    private sealed record SetTotals(int Count, double AverageRest, double Volume, double MonthVolume, double WeekVolume);

    private sealed record FavoriteExercise(string Name, string? NameUk, int Sessions);

    public async Task<TrainingStatistics> BuildAsync(int userId, CancellationToken cancellationToken)
    {
        var calendar = await calendars.ForAsync(userId, cancellationToken);
        var weekAgo = calendar.UtcNow.AddDays(-7);
        var sessions = await SessionTotalsAsync(userId, weekAgo, cancellationToken) ?? new(0, 0, calendar.UtcNow, 0, 0);
        var sets = await SetTotalsAsync(userId, weekAgo, calendar.MonthAgoUtc, cancellationToken) ?? new(0, 0, 0, 0, 0);
        var sessionDates = await db.WorkoutSessions.Where(s => s.UserId == userId).Select(s => s.SessionDate).ToListAsync(cancellationToken);
        var performed = db.PerformedExercises.Where(p => p.WorkoutSession.UserId == userId);
        var performedThisMonth = performed.Where(p => p.WorkoutSession.SessionDate >= calendar.MonthAgoUtc);
        var favorite = await FavoriteExerciseAsync(performed, cancellationToken);
        var records = await RecordsAsync(userId, cancellationToken);
        var bestProgress = await BestLoadGainAsync(userId, cancellationToken);
        // Weeks since the first workout, at least one, so a new journal is not divided by a fraction.
        var weeksActive = Math.Max(1, (calendar.UtcNow - sessions.First).TotalDays / 7);

        return new TrainingStatistics
        {
            WorkoutsCompleted = sessions.Count,
            TotalWorkoutMinutes = sessions.Minutes,
            AvgWorkoutDurationMinutes = PerWorkout(sessions.Minutes),
            LongestStreak = AthleteCalendar.LongestStreak(sessionDates.Select(calendar.DayOf)),
            AvgWeeklyWorkouts = Math.Round(sessions.Count / weeksActive, 1),
            TotalSetsCount = sets.Count,
            AvgSetsPerWorkout = PerWorkout(sets.Count),
            AvgRestSeconds = (int)sets.AverageRest,
            TotalVolume = Math.Round(sets.Volume, 1),
            MonthlyTotalTonnage = Math.Round(sets.MonthVolume, 1),
            Last7DaysVolume = Math.Round(sets.WeekVolume, 1),
            Last7DaysWorkouts = sessions.WeekCount,
            Last7DaysMinutes = sessions.WeekMinutes,
            UniqueExercisesCount = await CountExercisesAsync(performed, cancellationToken),
            ExercisesThisMonth = await CountExercisesAsync(performedThisMonth, cancellationToken),
            FavoriteExerciseName = favorite is null ? null : Localized.Pick(favorite.Name, favorite.NameUk),
            FavoriteExerciseCount = favorite?.Sessions ?? 0,
            BestProgressExercise = bestProgress.ExerciseName,
            BestProgressPercent = Math.Round(bestProgress.ProgressPercent, 1),
            TotalAwardsCount = await db.UserAchievements.CountAsync(a => a.UserId == userId, cancellationToken),
            RecentRecords = records.OrderByDescending(r => r.AchievedAt).Take(10).ToList()
        };

        double PerWorkout(int total) => sessions.Count == 0 ? 0 : Math.Round(total / (double)sessions.Count, 1);
    }

    public async Task<List<PersonalRecordItem>> RecordsAsync(int userId, CancellationToken cancellationToken)
    {
        var records = await db.PersonalRecords.AsNoTracking()
            .Where(pr => pr.UserId == userId)
            .Select(pr => new PersonalRecordItem
            {
                MuscleGroupName = Localized.Pick(pr.Exercise.MuscleSubGroup.MuscleGroup.Name, pr.Exercise.MuscleSubGroup.MuscleGroup.NameUk),
                MuscleSubGroupName = Localized.Pick(pr.Exercise.MuscleSubGroup.Name, pr.Exercise.MuscleSubGroup.NameUk),
                ExerciseName = Localized.Pick(pr.Exercise.Name, pr.Exercise.NameUk),
                MaxWeightKg = pr.MaxWeightKg,
                AchievedAt = pr.AchievedAt
            })
            .ToListAsync(cancellationToken);
        return records
            .OrderBy(pr => pr.MuscleGroupName, Localized.Order)
            .ThenBy(pr => pr.MuscleSubGroupName, Localized.Order)
            .ThenBy(pr => pr.ExerciseName, Localized.Order)
            .ToList();
    }

    private Task<SessionTotals?> SessionTotalsAsync(int userId, DateTime weekAgo, CancellationToken cancellationToken) =>
        db.WorkoutSessions.Where(s => s.UserId == userId).GroupBy(_ => 1).Select(g => new SessionTotals(
            g.Count(),
            g.Sum(s => s.DurationMinutes),
            g.Min(s => s.SessionDate),
            g.Count(s => s.SessionDate >= weekAgo),
            g.Where(s => s.SessionDate >= weekAgo).Sum(s => s.DurationMinutes))).SingleOrDefaultAsync(cancellationToken);

    private Task<SetTotals?> SetTotalsAsync(int userId, DateTime weekAgo, DateTime monthAgo, CancellationToken cancellationToken) =>
        db.Sets.Where(s => s.PerformedExercise.WorkoutSession.UserId == userId).GroupBy(_ => 1).Select(g => new SetTotals(
            g.Count(),
            g.Average(s => (double)s.RestSeconds),
            g.Sum(s => s.WeightKg * s.Reps),
            g.Where(s => s.PerformedExercise.WorkoutSession.SessionDate >= monthAgo).Sum(s => s.WeightKg * s.Reps),
            g.Where(s => s.PerformedExercise.WorkoutSession.SessionDate >= weekAgo).Sum(s => s.WeightKg * s.Reps))).SingleOrDefaultAsync(cancellationToken);

    private static async Task<FavoriteExercise?> FavoriteExerciseAsync(IQueryable<PerformedExercise> performed, CancellationToken cancellationToken)
    {
        var favorite = await performed
            .GroupBy(p => new { p.ExerciseId, p.Exercise.Name, p.Exercise.NameUk })
            .Select(g => new { g.Key.Name, g.Key.NameUk, Sessions = g.Select(p => p.WorkoutSessionId).Distinct().Count() })
            .OrderByDescending(x => x.Sessions).ThenBy(x => x.Name)
            .FirstOrDefaultAsync(cancellationToken);
        return favorite is null ? null : new(favorite.Name, favorite.NameUk, favorite.Sessions);
    }

    private static Task<int> CountExercisesAsync(IQueryable<PerformedExercise> performed, CancellationToken cancellationToken) =>
        performed.Select(p => p.ExerciseId).Distinct().CountAsync(cancellationToken);

    // The largest gain in load between the starting and the latest result at the same repetitions.
    private async Task<(string? ExerciseName, double ProgressPercent)> BestLoadGainAsync(int userId, CancellationToken cancellationToken)
    {
        var candidates = await db.ExerciseProgress.AsNoTracking()
            .Where(ep => ep.UserId == userId && ep.Exercise.Type == ExerciseType.StrengthTraining
                && ep.InitialWeightKg > 0 && ep.CurrentWeightKg > ep.InitialWeightKg && ep.InitialReps > 0 && ep.CurrentReps == ep.InitialReps)
            .Include(ep => ep.Exercise)
            .ToListAsync(cancellationToken);
        var best = candidates
            .Select(ep => (Name: (string?)Localized.Pick(ep.Exercise.Name, ep.Exercise.NameUk), Progress: ep.WeightChangePercent))
            .OrderByDescending(x => x.Progress)
            .FirstOrDefault();
        return best.Name is null ? (null, 0) : best;
    }
}
