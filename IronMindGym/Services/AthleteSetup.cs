using IronMindGym.Data;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public static class AthleteSetup
{
    public static Task<bool> IsCompleteAsync(IronMindDbContext db, int userId, CancellationToken cancellationToken) => db.Users.AnyAsync(u =>
        u.Id == userId && u.Benchmarks != null && u.Profile != null && u.Profile.HeightCm != null && u.WeightLogs.Any(), cancellationToken);
}
