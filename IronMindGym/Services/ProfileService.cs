using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Localization;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class ProfileService(IronMindDbContext db, AthleteCalendars calendars, StrengthService strength)
{
    public async Task<ProfileOverview> BuildOverviewAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().Include(u => u.Profile).Include(u => u.Benchmarks).SingleAsync(u => u.Id == userId, cancellationToken);
        var weighIn = await db.WeightLogs.LatestWeighInAsync(userId, cancellationToken);
        var rank = await strength.RankAsync(userId, cancellationToken);
        return new ProfileOverview(
            user.Username,
            user.Email,
            user.Profile?.Age ?? 0,
            Localized.Pick(rank.Rank.Name, rank.Rank.NameUk),
            rank.Coefficient,
            weighIn?.ValueKg,
            user.Profile?.HeightCm,
            weighIn?.Date,
            user.Benchmarks?.BenchPressKg,
            user.Benchmarks?.SquatKg,
            user.Benchmarks?.DeadliftKg,
            await db.WeightLogs.AsNoTracking().Where(w => w.UserId == userId).OrderByDescending(w => w.Date).Take(30)
                .Select(w => new WeightEntry(w.Date, w.ValueKg)).ToListAsync(cancellationToken),
            await db.UserAchievements.AsNoTracking().Where(a => a.UserId == userId).OrderByDescending(a => a.AchievedAt)
                .Select(a => new ProfileAchievement(
                    Localized.Pick(a.Achievement.Name, a.Achievement.NameUk),
                    Localized.Pick(a.Achievement.ConditionDescription, a.Achievement.ConditionDescriptionUk),
                    a.AchievedAt))
                .ToListAsync(cancellationToken));
    }

    public async Task LogWeightAsync(int userId, DateOnly date, double weightKg, CancellationToken cancellationToken)
    {
        (await calendars.ForAsync(userId, cancellationToken)).EnsureJournalDay(date);
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        if (!await AthleteSetup.IsCompleteAsync(db, userId, cancellationToken))
            throw new DomainValidationException("Complete your profile first.");
        await AthleteSetup.SaveWeighInAsync(db, userId, weightKg, date, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
