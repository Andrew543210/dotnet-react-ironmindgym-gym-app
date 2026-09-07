using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class ProfileSettingsService(IronMindDbContext db, AthleteCalendars calendars, SetupService setup, AchievementService achievements)
{
    public async Task<ProfileSettingsResponse> FormAsync(int userId, CancellationToken cancellationToken) =>
        new(await CurrentAsync(userId, cancellationToken), await setup.SplitTypesAsync(cancellationToken));

    public async Task SaveLanguageAsync(int userId, Language language, CancellationToken cancellationToken)
    {
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        var profile = await db.Profiles.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        if (profile is null)
        {
            profile = new Profile { UserId = userId };
            db.Profiles.Add(profile);
        }
        profile.Language = language;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SaveAsync(int userId, ProfileSettings settings, CancellationToken cancellationToken)
    {
        await AthleteSetup.EnsureSplitExistsAsync(db, settings.SplitTypeId, cancellationToken);
        var timeZone = string.IsNullOrWhiteSpace(settings.TimeZone) ? null : settings.TimeZone.Trim();
        if (timeZone is not null && !AthleteCalendar.TryFindZone(timeZone, out _))
            throw new DomainValidationException("Enter a time zone such as Europe/Kyiv, or leave it empty to use UTC.", nameof(settings.TimeZone));
        var username = settings.Username.Trim();
        await using var transaction = await WriteLock.BeginForAthleteAsync(db, userId, cancellationToken);
        if (await db.Users.AnyAsync(u => u.Id != userId && u.Username == username, cancellationToken))
            throw UsernameTaken();
        var user = await db.Users.Include(u => u.Profile).Include(u => u.Benchmarks).SingleAsync(u => u.Id == userId, cancellationToken);
        user.Username = username;
        await AthleteSetup.ApplyAsync(db, user, settings, cancellationToken);
        Apply(user.Profile!, settings, timeZone);
        await RecordWeightIfChangedAsync(userId, settings.WeightKg, calendars.InZone(timeZone).Today, cancellationToken);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (DbErrors.IsUniqueViolation(ex))
        {
            // Another account took the username between the check above and the update.
            throw UsernameTaken();
        }
        calendars.Forget(userId);
        await achievements.AwardEarnedAsync(userId, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<ProfileSettings> CurrentAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().Include(u => u.Profile).Include(u => u.Benchmarks).SingleAsync(u => u.Id == userId, cancellationToken);
        var bodyweightKg = (await db.WeightLogs.LatestWeighInAsync(userId, cancellationToken))?.ValueKg;
        var plan = await db.WorkoutPlans.PlanOfAsync(userId, cancellationToken);
        return new ProfileSettings
        {
            Username = user.Username,
            Age = user.Profile?.Age ?? 0,
            TimeZone = user.Profile?.TimeZone,
            CalorieTarget = user.Profile?.CalorieTarget,
            ProteinTarget = user.Profile?.ProteinTarget,
            FatTarget = user.Profile?.FatTarget,
            CarbsTarget = user.Profile?.CarbsTarget,
            EnergyEquation = user.Profile?.EnergyEquation ?? EnergyEquation.None,
            WeightKg = bodyweightKg ?? 70,
            HeightCm = user.Profile?.HeightCm ?? 175,
            BenchPressKg = user.Benchmarks?.BenchPressKg ?? 0,
            SquatKg = user.Benchmarks?.SquatKg ?? 0,
            DeadliftKg = user.Benchmarks?.DeadliftKg ?? 0,
            WorkoutsPerWeek = plan?.WorkoutsPerWeek ?? 3,
            SplitTypeId = plan?.SplitTypeId ?? await db.SplitTypes.OrderBy(s => s.Id).Select(s => s.Id).FirstAsync(cancellationToken)
        };
    }

    // The settings form always sends the bodyweight; only a real change is a weigh-in for today.
    private async Task RecordWeightIfChangedAsync(int userId, double weightKg, DateOnly today, CancellationToken cancellationToken)
    {
        var latest = await db.WeightLogs.LatestWeighInAsync(userId, cancellationToken);
        if (latest is null || Math.Abs(latest.ValueKg - weightKg) > 0.001)
            await AthleteSetup.SaveWeighInAsync(db, userId, weightKg, today, cancellationToken);
    }

    private static void Apply(Profile profile, ProfileSettings settings, string? timeZone)
    {
        profile.Age = settings.Age;
        profile.TimeZone = timeZone;
        profile.CalorieTarget = settings.CalorieTarget;
        profile.ProteinTarget = settings.ProteinTarget;
        profile.FatTarget = settings.FatTarget;
        profile.CarbsTarget = settings.CarbsTarget;
        profile.EnergyEquation = settings.EnergyEquation;
    }

    private static DomainValidationException UsernameTaken() =>
        new("This username is already taken.", nameof(ProfileSettings.Username));
}
