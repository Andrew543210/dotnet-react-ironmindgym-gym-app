using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Localization;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

// Reads the journal: the list of finished workouts and one workout with its results.
public sealed class WorkoutHistoryService(IronMindDbContext db)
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

    public async Task<WorkoutDetailsResponse?> DetailsAsync(int userId, int sessionId, CancellationToken cancellationToken)
    {
        var session = await db.WorkoutSessions.AsNoTracking()
            .Include(s => s.PerformedExercises).ThenInclude(pe => pe.Exercise)
            .Include(s => s.PerformedExercises).ThenInclude(pe => pe.Sets).ThenInclude(set => set.SetType)
            .Include(s => s.SplitDay)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId, cancellationToken);
        if (session is null)
            return null;
        var sets = session.PerformedExercises.SelectMany(pe => pe.Sets).ToList();
        return new WorkoutDetailsResponse(
            session.Id,
            WorkoutNames.Of(session.SplitDay?.WorkoutName, session.SplitDay?.WorkoutNameUk),
            session.SessionDate,
            session.DurationMinutes,
            session.Rating,
            session.Notes,
            session.PerformedExercises.OrderBy(p => p.OrderInWorkout).Select(Describe).ToList(),
            sets.Count > 0 ? Math.Round(sets.Average(s => s.RestSeconds), 1) : 0);
    }

    private static PerformedExerciseResponse Describe(PerformedExercise performed) => new(
        Localized.Pick(performed.Exercise.Name, performed.Exercise.NameUk),
        performed.Exercise.Type,
        performed.Sets.OrderBy(s => s.SetNumber)
            .Select(s => new WorkoutSetResponse(s.SetNumber, Localized.Pick(s.SetType.Name, s.SetType.NameUk),
                s.WeightKg, s.Reps, s.DurationSeconds, s.Intensity, s.RestSeconds))
            .ToList());
}
