using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace IronMindGym.Data;

// Serializes an athlete's check-then-insert writes, so a double tap or a retry cannot save twice.
// The lock belongs to the transaction, and PostgreSQL releases it when the transaction ends.
public static class WriteLock
{
    private const int AthleteScope = 1;
    private const int SeedScope = 2;

    public static Task<IDbContextTransaction> BeginForAthleteAsync(IronMindDbContext db, int userId, CancellationToken cancellationToken) =>
        BeginAsync(db, AthleteScope, [userId], cancellationToken);

    // Ids are locked in ascending order, so two requests never deadlock.
    public static Task<IDbContextTransaction> BeginForAthletesAsync(IronMindDbContext db, int[] userIds, CancellationToken cancellationToken) =>
        BeginAsync(db, AthleteScope, userIds.Distinct().Order(), cancellationToken);

    public static Task<IDbContextTransaction> BeginForSeedingAsync(IronMindDbContext db, CancellationToken cancellationToken) =>
        BeginAsync(db, SeedScope, [0], cancellationToken);

    private static async Task<IDbContextTransaction> BeginAsync(IronMindDbContext db, int scope, IEnumerable<int> keys, CancellationToken cancellationToken)
    {
        var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var key in keys)
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({scope}, {key})", cancellationToken);
            return transaction;
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
    }
}
