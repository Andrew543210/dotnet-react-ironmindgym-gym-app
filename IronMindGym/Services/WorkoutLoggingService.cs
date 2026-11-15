using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Localization;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

// Writes the journal: what the logger needs to start, the finished workout and its removal.
public sealed class WorkoutLoggingService(IronMindDbContext db, TimeProvider clock, AthleteCalendars calendars, ExerciseCatalog catalog, PersonalRecordService records, AchievementService achievements)
{
    public const int MaxSets = 200;

    private sealed record CheckedSet(WorkoutSetInput Input, TrackedResult Result);

    public async Task<WorkoutLoggerResponse> OptionsAsync(int userId, CancellationToken cancellationToken)
    {
        var activePlan = await db.WorkoutPlans.AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => new { p.SplitTypeId, Name = Localized.Pick(p.SplitType.Name, p.SplitType.NameUk) })
            .FirstOrDefaultAsync(cancellationToken);
        var splits = await db.SplitTypes.AsNoTracking()
            .Where(s => activePlan == null || s.Id == activePlan.SplitTypeId)
            .Select(s => new { s.Id, s.Name, s.NameUk, Days = s.Days.OrderBy(d => d.Position).Select(d => new { d.Id, d.Name, d.NameUk }).ToList() })
            .ToListAsync(cancellationToken);
        var setTypes = await db.SetTypes.AsNoTracking().Select(s => new { s.Id, s.Code, s.Name, s.NameUk }).ToListAsync(cancellationToken);
        var defaultSetTypeId = setTypes.FirstOrDefault(s => s.Code == SetTypeCode.Working)?.Id ?? setTypes.FirstOrDefault()?.Id ?? 0;
        return new WorkoutLoggerResponse(
            activePlan?.Name,
            activePlan?.SplitTypeId,
            splits
                .Select(s => new SplitTypeOption(s.Id, Localized.Pick(s.Name, s.NameUk),
                    s.Days.Select(d => new SplitDayOption(d.Id, Localized.Pick(d.Name, d.NameUk))).ToList()))
                .OrderBy(s => s.Name, Localized.Order)
                .ToList(),
            setTypes.Select(s => new OptionResponse(s.Id, Localized.Pick(s.Name, s.NameUk)))
                .OrderBy(s => s.Id == defaultSetTypeId ? 0 : 1).ThenBy(s => s.Name, Localized.Order).ToList(),
            defaultSetTypeId,
            await catalog.ItemsAsync(cancellationToken));
    }

    public async Task<PreviousSetResponse?> PreviousSetAsync(int userId, int exerciseId, CancellationToken cancellationToken)
    {
        var previous = await db.Sets.AsNoTracking()
            .Where(s => s.PerformedExercise.ExerciseId == exerciseId && s.PerformedExercise.WorkoutSession.UserId == userId)
            .OrderByDescending(s => s.PerformedExercise.WorkoutSession.SessionDate)
            .ThenByDescending(s => s.PerformedExercise.WorkoutSessionId)
            .ThenByDescending(s => s.PerformedExercise.OrderInWorkout)
            .ThenByDescending(s => s.SetNumber)
            .Select(s => new { s.WeightKg, s.Reps, s.DurationSeconds, s.Intensity, s.RestSeconds, s.SetTypeId, Date = s.PerformedExercise.WorkoutSession.SessionDate })
            .FirstOrDefaultAsync(cancellationToken);
        if (previous is null)
            return null;
        var calendar = await calendars.ForAsync(userId, cancellationToken);
        return new PreviousSetResponse(previous.WeightKg, previous.Reps, previous.DurationSeconds, previous.Intensity,
            previous.RestSeconds, previous.SetTypeId, calendar.DayOf(previous.Date));
    }

    public async Task<int> SaveAsync(int userId, SaveWorkoutRequest workout, CancellationToken cancellationToken)
    {
        var sets = await CheckWorkoutAsync(workout, cancellationToken);
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        if (workout.DraftId is { } draftId)
        {
            // A retried save returns the workout it already made; otherwise the draft is replaced by the workout.
            var savedId = await db.WorkoutSessions.Where(s => s.UserId == userId && s.DraftId == draftId)
                .Select(s => (int?)s.Id).FirstOrDefaultAsync(cancellationToken);
            if (savedId.HasValue)
                return savedId.Value;
            await db.WorkoutDrafts.Where(d => d.UserId == userId && d.DraftId == draftId).ExecuteDeleteAsync(cancellationToken);
        }
        var session = NewSession(userId, workout, sets);
        db.WorkoutSessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);
        await records.RecalculateAsync(userId, session.PerformedExercises.Select(p => p.ExerciseId), cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await achievements.AwardEarnedAsync(userId, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return session.Id;
    }

    public async Task<bool> DeleteAsync(int userId, int sessionId, CancellationToken cancellationToken)
    {
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        var exerciseIds = await db.PerformedExercises
            .Where(p => p.WorkoutSessionId == sessionId && p.WorkoutSession.UserId == userId)
            .Select(p => p.ExerciseId).Distinct().ToListAsync(cancellationToken);
        if (await db.WorkoutSessions.Where(s => s.Id == sessionId && s.UserId == userId).ExecuteDeleteAsync(cancellationToken) == 0)
            return false;
        await records.RecalculateAsync(userId, exerciseIds, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private async Task<List<CheckedSet>> CheckWorkoutAsync(SaveWorkoutRequest workout, CancellationToken cancellationToken)
    {
        if (workout.Sets is null || workout.Sets.Count is < 1 or > MaxSets || workout.Sets.Any(s => s is null))
            throw new DomainValidationException($"Add between 1 and {MaxSets} sets before saving.", nameof(SaveWorkoutRequest.Sets));
        var sets = await CheckSetsAsync(workout.Sets, cancellationToken);
        if (workout.SplitDayId.HasValue && !await db.SplitDays.AnyAsync(d => d.Id == workout.SplitDayId, cancellationToken))
            throw new DomainValidationException("Choose a valid training day.", nameof(SaveWorkoutRequest.SplitDayId));
        return sets;
    }

    private async Task<List<CheckedSet>> CheckSetsAsync(List<WorkoutSetInput> sets, CancellationToken cancellationToken)
    {
        var exerciseIds = sets.Select(s => s.ExerciseId).Distinct().ToList();
        var types = await db.Exercises.AsNoTracking().Where(e => exerciseIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => e.Type, cancellationToken);
        var setTypeIds = await db.SetTypes.Select(s => s.Id).ToHashSetAsync(cancellationToken);
        return sets.Select(set =>
        {
            if (!types.TryGetValue(set.ExerciseId, out var type) || !setTypeIds.Contains(set.SetTypeId))
                throw new DomainValidationException("Choose valid exercises and set types.", nameof(SaveWorkoutRequest.Sets));
            TrackingRules.CheckRest(set.RestSeconds);
            return new CheckedSet(set, TrackingRules.Check(type, set.WeightKg, set.Reps, set.DurationSeconds, set.Intensity));
        }).ToList();
    }

    // Consecutive sets of one exercise form one block, so supersets and circuits keep their order.
    private WorkoutSession NewSession(int userId, SaveWorkoutRequest workout, List<CheckedSet> sets)
    {
        var session = new WorkoutSession
        {
            UserId = userId,
            SessionDate = clock.UtcNow(),
            DraftId = workout.DraftId,
            DurationMinutes = workout.DurationMinutes,
            SplitDayId = workout.SplitDayId,
            Rating = workout.ReviewRating,
            Notes = string.IsNullOrWhiteSpace(workout.ReviewComment) ? null : workout.ReviewComment.Trim()
        };
        PerformedExercise? block = null;
        var setNumbers = new Dictionary<int, int>();
        foreach (var (set, result) in sets)
        {
            if (block?.ExerciseId != set.ExerciseId)
            {
                block = new PerformedExercise { ExerciseId = set.ExerciseId, WorkoutSession = session, OrderInWorkout = session.PerformedExercises.Count + 1 };
                session.PerformedExercises.Add(block);
            }
            setNumbers[set.ExerciseId] = setNumbers.GetValueOrDefault(set.ExerciseId) + 1;
            block.Sets.Add(new WorkoutSet
            {
                SetNumber = setNumbers[set.ExerciseId],
                SetTypeId = set.SetTypeId,
                WeightKg = result.WeightKg,
                Reps = result.Reps,
                DurationSeconds = result.DurationSeconds,
                Intensity = result.Intensity,
                RestSeconds = set.RestSeconds
            });
        }
        return session;
    }
}
