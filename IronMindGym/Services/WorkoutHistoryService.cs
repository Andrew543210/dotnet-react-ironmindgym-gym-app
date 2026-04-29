using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Localization;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

// Reads the journal: the list of finished workouts and one workout with its results.
public sealed class WorkoutHistoryService(IronMindDbContext db, AthleteCalendars calendars)
{
    private const int PageSize = 20;

    public async Task<WorkoutHistoryResponse> ListAsync(int userId, int page, CancellationToken cancellationToken)
    {
        page = Math.Clamp(page, 1, 10000);
        var rows = await db.WorkoutSessions.AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.SessionDate).ThenByDescending(s => s.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize + 1)
            .Select(WorkoutNames.ListItem)
            .ToListAsync(cancellationToken);
        return new WorkoutHistoryResponse(rows.Take(PageSize).ToList(), page, rows.Count > PageSize);
    }

    public async Task<WorkoutDetailsResponse?> DetailsAsync(int ownerId, int sessionId, int viewerId, CancellationToken cancellationToken)
    {
        var session = await db.WorkoutSessions.AsNoTracking()
            .Include(s => s.PerformedExercises).ThenInclude(pe => pe.Exercise)
            .Include(s => s.PerformedExercises).ThenInclude(pe => pe.Sets).ThenInclude(set => set.SetType)
            .Include(s => s.SplitDay)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == ownerId, cancellationToken);
        if (session is null)
            return null;
        var isOwner = viewerId == ownerId;
        var sets = session.PerformedExercises.SelectMany(pe => pe.Sets).ToList();
        return new WorkoutDetailsResponse(
            session.Id,
            WorkoutNames.Of(session.SplitDay?.WorkoutName, session.SplitDay?.WorkoutNameUk),
            session.SessionDate,
            session.DurationMinutes,
            session.Rating,
            session.Notes,
            session.PerformedExercises.OrderBy(p => p.OrderInWorkout).Select(Describe).ToList(),
            sets.Count > 0 ? Math.Round(sets.Average(s => s.RestSeconds), 1) : 0,
            isOwner ? await RemainingThisWeekAsync(ownerId, cancellationToken) : null,
            await BuildExerciseStatsAsync(session, cancellationToken),
            isOwner,
            await db.ActivityLikes.CountAsync(x => x.WorkoutSessionId == sessionId, cancellationToken),
            await db.ActivityLikes.AnyAsync(x => x.WorkoutSessionId == sessionId && x.UserId == viewerId, cancellationToken),
            await db.FriendComments.AsNoTracking()
                .Where(x => x.WorkoutSessionId == sessionId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new WorkoutComment { AuthorUsername = x.Author.Username, Text = x.Text, CreatedAt = x.CreatedAt })
                .ToListAsync(cancellationToken));
    }

    private static PerformedExerciseResponse Describe(PerformedExercise performed) => new(
        Localized.Pick(performed.Exercise.Name, performed.Exercise.NameUk),
        performed.Exercise.Type,
        performed.Sets.OrderBy(s => s.SetNumber)
            .Select(s => new WorkoutSetResponse(s.SetNumber, Localized.Pick(s.SetType.Name, s.SetType.NameUk),
                s.WeightKg, s.Reps, s.DurationSeconds, s.Intensity, s.RestSeconds))
            .ToList());

    private async Task<int> RemainingThisWeekAsync(int userId, CancellationToken cancellationToken)
    {
        var calendar = await calendars.ForAsync(userId, cancellationToken);
        var planned = await db.WorkoutPlans.WorkoutsPerWeekAsync(userId, cancellationToken);
        return Math.Max(planned - await db.WorkoutSessions.WorkoutsThisWeekAsync(userId, calendar, cancellationToken), 0);
    }

    // Compared with the best load logged before this workout, so later workouts never change it.
    public async Task<List<ExerciseWorkoutSummary>> BuildExerciseStatsAsync(WorkoutSession session, CancellationToken cancellationToken)
    {
        var exerciseIds = session.PerformedExercises.Select(p => p.ExerciseId).Distinct().ToList();
        var previousRecords = await db.Sets.AsNoTracking()
            .Where(s => s.PerformedExercise.WorkoutSession.UserId == session.UserId
                && exerciseIds.Contains(s.PerformedExercise.ExerciseId)
                && s.PerformedExercise.Exercise.Type == ExerciseType.StrengthTraining
                && (s.PerformedExercise.WorkoutSession.SessionDate < session.SessionDate
                    || (s.PerformedExercise.WorkoutSession.SessionDate == session.SessionDate
                        && s.PerformedExercise.WorkoutSessionId < session.Id)))
            .GroupBy(s => s.PerformedExercise.ExerciseId)
            .Select(g => new { ExerciseId = g.Key, Weight = g.Max(s => s.WeightKg) })
            .ToDictionaryAsync(x => x.ExerciseId, x => x.Weight, cancellationToken);
        return session.PerformedExercises.OrderBy(p => p.OrderInWorkout).GroupBy(p => p.ExerciseId)
            .Select(group => Summarize(group, previousRecords.GetValueOrDefault(group.Key)))
            .ToList();
    }

    private static ExerciseWorkoutSummary Summarize(IEnumerable<PerformedExercise> blocks, double previousBestKg)
    {
        var exercise = blocks.First().Exercise;
        var sets = blocks.SelectMany(p => p.Sets).ToList();
        var heaviest = sets.Max(s => s.WeightKg);
        var tracksLoad = exercise.Type == ExerciseType.StrengthTraining;
        return new ExerciseWorkoutSummary
        {
            ExerciseName = Localized.Pick(exercise.Name, exercise.NameUk),
            SetsCount = sets.Count,
            TracksLoad = tracksLoad,
            HeaviestLoadKg = heaviest,
            PercentOfPreviousBest = tracksLoad && previousBestKg > 0 ? Math.Round(heaviest / previousBestKg * 100, 1) : null,
            IsNewRecord = tracksLoad && heaviest > 0 && heaviest > previousBestKg
        };
    }
}
