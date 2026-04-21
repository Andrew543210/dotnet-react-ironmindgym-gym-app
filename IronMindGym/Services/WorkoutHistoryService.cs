using IronMindGym.Contracts;
using IronMindGym.Data;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

// Reads the journal: the list of finished workouts.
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
}
