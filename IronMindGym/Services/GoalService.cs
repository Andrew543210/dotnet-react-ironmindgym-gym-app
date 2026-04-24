using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class GoalService(IronMindDbContext db, AthleteCalendars calendars)
{
    public const int MaxActiveGoals = 20;

    public Task<List<GoalResponse>> ListAsync(int userId, CancellationToken cancellationToken) => db.UserGoals.AsNoTracking()
        .Where(g => g.UserId == userId)
        .OrderBy(g => g.IsCompleted).ThenBy(g => g.Deadline)
        .Select(g => new GoalResponse(g.Id, g.Title, g.Deadline, g.IsCompleted))
        .ToListAsync(cancellationToken);

    public async Task CreateAsync(int userId, string title, DateOnly deadline, CancellationToken cancellationToken)
    {
        var today = (await calendars.ForAsync(userId, cancellationToken)).Today;
        if (deadline < today || deadline > today.AddYears(5))
            throw new DomainValidationException("Choose a deadline between today and five years from now.", nameof(GoalRequest.Deadline));
        db.UserGoals.Add(new UserGoal { UserId = userId, Title = title, Deadline = deadline });
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> SetCompletedAsync(int userId, int id, bool completed, CancellationToken cancellationToken) =>
        await db.UserGoals.Where(g => g.Id == id && g.UserId == userId)
            .ExecuteUpdateAsync(update => update.SetProperty(g => g.IsCompleted, completed), cancellationToken) > 0;

    public async Task<bool> DeleteAsync(int userId, int id, CancellationToken cancellationToken) =>
        await db.UserGoals.Where(g => g.Id == id && g.UserId == userId).ExecuteDeleteAsync(cancellationToken) > 0;
}
