using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Localization;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class ExerciseProgressService(IronMindDbContext db, TimeProvider clock, FriendshipService friendships, StrengthService strength)
{
    public async Task<List<ExerciseProgressEntry>> ListAsync(int userId, CancellationToken cancellationToken)
    {
        var entries = await db.ExerciseProgress.AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => new ExerciseProgressEntry
            {
                ExerciseId = p.ExerciseId,
                ExerciseName = Localized.Pick(p.Exercise.Name, p.Exercise.NameUk),
                MuscleSubGroup = Localized.Pick(p.Exercise.MuscleSubGroup.Name, p.Exercise.MuscleSubGroup.NameUk),
                MuscleGroup = Localized.Pick(p.Exercise.MuscleSubGroup.MuscleGroup.Name, p.Exercise.MuscleSubGroup.MuscleGroup.NameUk),
                ExerciseType = p.Exercise.Type,
                InitialWeightKg = p.InitialWeightKg,
                InitialReps = p.InitialReps,
                InitialDurationSeconds = p.InitialDurationSeconds,
                InitialIntensity = p.InitialIntensity,
                InitialRecordedAt = p.InitialRecordedAt,
                CurrentWeightKg = p.CurrentWeightKg,
                CurrentReps = p.CurrentReps,
                CurrentDurationSeconds = p.CurrentDurationSeconds,
                CurrentIntensity = p.CurrentIntensity,
                CurrentRecordedAt = p.CurrentRecordedAt
            })
            .ToListAsync(cancellationToken);
        return entries.OrderBy(p => p.ExerciseName, Localized.Order).ToList();
    }

    public async Task<ProgressPair?> ResultsAsync(int userId, int exerciseId, CancellationToken cancellationToken)
    {
        var saved = await db.ExerciseProgress.AsNoTracking().Include(p => p.Exercise)
            .FirstOrDefaultAsync(p => p.UserId == userId && p.ExerciseId == exerciseId, cancellationToken);
        return saved?.Exercise.Type switch
        {
            null => null,
            ExerciseType.StrengthTraining => new(exerciseId, saved.InitialWeightKg, saved.InitialReps, saved.CurrentWeightKg, saved.CurrentReps),
            ExerciseType.Cardio => new(exerciseId, saved.InitialDurationSeconds, saved.InitialIntensity, saved.CurrentDurationSeconds, saved.CurrentIntensity),
            _ => new(exerciseId, saved.InitialDurationSeconds, saved.InitialWeightKg, saved.CurrentDurationSeconds, saved.CurrentWeightKg)
        };
    }

    // Both results are saved together: when either is invalid, neither changes.
    public async Task SaveResultsAsync(int userId, int exerciseId, ProgressResultsRequest request, CancellationToken cancellationToken)
    {
        var exercise = await FindExerciseAsync(exerciseId, cancellationToken);
        var initial = TrackingRules.CheckPair(exercise.Type, request.InitialValue1!.Value, request.InitialValue2!.Value);
        var current = TrackingRules.CheckPair(exercise.Type, request.CurrentValue1!.Value, request.CurrentValue2!.Value);
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        var progress = await db.ExerciseProgress.FirstOrDefaultAsync(p => p.UserId == userId && p.ExerciseId == exercise.Id, cancellationToken);
        if (progress is null)
        {
            progress = new ExerciseProgress { UserId = userId, ExerciseId = exercise.Id };
            db.ExerciseProgress.Add(progress);
        }
        // The form sends both results; one that did not change keeps the day it was recorded.
        var now = clock.UtcNow();
        if (initial != new TrackedResult(progress.InitialWeightKg, progress.InitialReps, progress.InitialDurationSeconds, progress.InitialIntensity))
            SetInitial(progress, initial, now);
        if (current != new TrackedResult(progress.CurrentWeightKg, progress.CurrentReps, progress.CurrentDurationSeconds, progress.CurrentIntensity))
            SetCurrent(progress, current, now);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SaveCurrentAsync(int userId, int exerciseId, CurrentResultRequest request, CancellationToken cancellationToken)
    {
        var exercise = await FindExerciseAsync(exerciseId, cancellationToken);
        var result = TrackingRules.Check(exercise.Type, request.WeightKg ?? 0, request.Reps ?? 0, request.DurationSeconds ?? 0, request.Intensity ?? 0);
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        var progress = await db.ExerciseProgress.FirstOrDefaultAsync(p => p.UserId == userId && p.ExerciseId == exerciseId, cancellationToken)
            ?? throw new DomainValidationException("Save initial results first.");
        SetCurrent(progress, result, clock.UtcNow());
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<FriendProgressResponse?> OfFriendAsync(int viewerId, int friendId, CancellationToken cancellationToken)
    {
        if (!await friendships.AreFriendsAsync(viewerId, friendId, cancellationToken))
            return null;
        var username = await db.Users.Where(u => u.Id == friendId).Select(u => u.Username).SingleAsync(cancellationToken);
        var rank = await strength.RankAsync(friendId, cancellationToken);
        return new FriendProgressResponse(username, rank.Coefficient, await ListAsync(friendId, cancellationToken));
    }

    public async Task<bool> DeleteAsync(int userId, int exerciseId, CancellationToken cancellationToken)
    {
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        var deleted = await db.ExerciseProgress.Where(p => p.UserId == userId && p.ExerciseId == exerciseId).ExecuteDeleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return deleted > 0;
    }

    private async Task<Exercise> FindExerciseAsync(int exerciseId, CancellationToken cancellationToken) =>
        await db.Exercises.AsNoTracking().FirstOrDefaultAsync(e => e.Id == exerciseId, cancellationToken)
        ?? throw new DomainValidationException("Choose a valid exercise.", nameof(ExerciseProgress.ExerciseId));

    private static void SetInitial(ExerciseProgress progress, TrackedResult result, DateTime now)
    {
        progress.InitialWeightKg = result.WeightKg;
        progress.InitialReps = result.Reps;
        progress.InitialDurationSeconds = result.DurationSeconds;
        progress.InitialIntensity = result.Intensity;
        progress.InitialRecordedAt = now;
    }

    private static void SetCurrent(ExerciseProgress progress, TrackedResult result, DateTime now)
    {
        progress.CurrentWeightKg = result.WeightKg;
        progress.CurrentReps = result.Reps;
        progress.CurrentDurationSeconds = result.DurationSeconds;
        progress.CurrentIntensity = result.Intensity;
        progress.CurrentRecordedAt = now;
    }
}
