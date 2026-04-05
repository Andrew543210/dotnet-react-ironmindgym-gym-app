using IronMindGym.Data;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(IronMindDbContext db, CancellationToken cancellationToken)
    {
        await using var transaction = await WriteLock.BeginForSeedingAsync(db, cancellationToken);
        await EnsureSplitTypesAsync(db, cancellationToken);
        await EnsureSetTypesAsync(db, cancellationToken);
        await ExerciseCatalogSeeder.SyncAsync(db, cancellationToken);
        await EnsureRankLadderAsync(db, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task EnsureSplitTypesAsync(IronMindDbContext db, CancellationToken cancellationToken)
    {
        var existing = await db.SplitTypes.ToDictionaryAsync(s => s.Code, cancellationToken);
        var existingDays = await db.SplitDays.ToDictionaryAsync(d => d.Code, cancellationToken);
        foreach (var definition in ReferenceData.SplitTypes)
        {
            if (!existing.TryGetValue(definition.Code, out var split))
            {
                split = new SplitType { Code = definition.Code };
                db.SplitTypes.Add(split);
            }
            (split.Name, split.NameUk) = (definition.Name, definition.NameUk);
            foreach (var (day, position) in definition.Days.Select((day, index) => (day, index + 1)))
            {
                if (!existingDays.TryGetValue(day.Code, out var splitDay))
                {
                    splitDay = new SplitDay { Code = day.Code };
                    db.SplitDays.Add(splitDay);
                }
                splitDay.SplitType = split;
                splitDay.Position = position;
                (splitDay.Name, splitDay.NameUk) = (day.Name, day.NameUk);
                (splitDay.WorkoutName, splitDay.WorkoutNameUk) = (day.WorkoutName, day.WorkoutNameUk);
            }
        }
    }

    private static async Task EnsureSetTypesAsync(IronMindDbContext db, CancellationToken cancellationToken)
    {
        var existing = await db.SetTypes.ToDictionaryAsync(s => s.Code, cancellationToken);
        foreach (var (code, name, nameUk) in ReferenceData.SetTypes)
        {
            if (!existing.TryGetValue(code, out var setType))
            {
                setType = new SetType { Code = code };
                db.SetTypes.Add(setType);
            }
            (setType.Name, setType.NameUk) = (name, nameUk);
        }
    }

    // Nothing points at a rank, so a rank left out of the ladder is removed.
    private static async Task EnsureRankLadderAsync(IronMindDbContext db, CancellationToken cancellationToken)
    {
        var existing = await db.Ranks.ToListAsync(cancellationToken);
        db.Ranks.RemoveRange(existing.Where(stored => !StrengthRanks.Ladder.Any(rank => rank.Name == stored.Name)));
        foreach (var rank in StrengthRanks.Ladder)
        {
            var stored = existing.FirstOrDefault(r => r.Name == rank.Name);
            if (stored is null)
            {
                stored = new StrengthRank { Name = rank.Name };
                db.Ranks.Add(stored);
            }
            (stored.NameUk, stored.MinStrengthCoefficient) = (rank.NameUk, rank.MinStrengthCoefficient);
        }
    }
}
