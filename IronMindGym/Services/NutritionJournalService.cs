using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class NutritionJournalService(IronMindDbContext db, AthleteCalendars calendars, AchievementService achievements)
{
    private const int RecentDays = 30;

    public async Task<NutritionDay> DayAsync(int userId, DateOnly? date, CancellationToken cancellationToken)
    {
        var day = date ?? (await calendars.ForAsync(userId, cancellationToken)).Today;
        var log = await db.DailyNutritions.AsNoTracking().FirstOrDefaultAsync(n => n.UserId == userId && n.Date == day, cancellationToken)
            ?? new DailyNutrition { UserId = userId, Date = day };
        var recent = await db.DailyNutritions.AsNoTracking().Where(n => n.UserId == userId)
            .OrderByDescending(n => n.Date).Take(RecentDays).ToListAsync(cancellationToken);
        var weekStart = day.DayNumber < 6 ? DateOnly.MinValue : day.AddDays(-6);
        var week = await db.DailyNutritions.AsNoTracking()
            .Where(n => n.UserId == userId && n.Date <= day && n.Date >= weekStart).ToListAsync(cancellationToken);
        return new NutritionDay(
            day,
            log.Id != 0,
            log.CaloriesKcal,
            log.ProteinG,
            log.FatG,
            log.CarbsG,
            NutritionAdviceService.BuildAdvice(log, await SnapshotAsync(userId, cancellationToken), week),
            recent.Select(n => new NutritionLogEntry(n.Date, n.CaloriesKcal, n.ProteinG, n.FatG, n.CarbsG)).ToList());
    }

    public async Task SaveAsync(int userId, DateOnly day, NutritionEntryRequest entry, CancellationToken cancellationToken)
    {
        (await calendars.ForAsync(userId, cancellationToken)).EnsureJournalDay(day);
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        var log = await db.DailyNutritions.FirstOrDefaultAsync(n => n.UserId == userId && n.Date == day, cancellationToken);
        if (log is null)
        {
            log = new DailyNutrition { UserId = userId, Date = day };
            db.DailyNutritions.Add(log);
        }
        log.CaloriesKcal = entry.CaloriesKcal;
        log.ProteinG = entry.ProteinG;
        log.FatG = entry.FatG;
        log.CarbsG = entry.CarbsG;
        await db.SaveChangesAsync(cancellationToken);
        await achievements.AwardEarnedAsync(userId, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int userId, DateOnly day, CancellationToken cancellationToken)
    {
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        var deleted = await db.DailyNutritions.Where(n => n.UserId == userId && n.Date == day).ExecuteDeleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return deleted > 0;
    }

    private async Task<NutritionProfileSnapshot> SnapshotAsync(int userId, CancellationToken cancellationToken)
    {
        var profile = await db.Profiles.AsNoTracking().FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        return new NutritionProfileSnapshot
        {
            WeightKg = (await db.WeightLogs.LatestWeighInAsync(userId, cancellationToken))?.ValueKg,
            HeightCm = profile?.HeightCm,
            Age = profile?.Age,
            CalorieTarget = profile?.CalorieTarget,
            ProteinTarget = profile?.ProteinTarget,
            FatTarget = profile?.FatTarget,
            CarbsTarget = profile?.CarbsTarget,
            EnergyEquation = profile?.EnergyEquation ?? EnergyEquation.None,
            WorkoutsPerWeek = await db.WorkoutPlans.WorkoutsPerWeekAsync(userId, cancellationToken)
        };
    }
}
