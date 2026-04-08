using IronMindGym.Contracts;
using IronMindGym.Data;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class AccountService(IronMindDbContext db, AthleteCalendars calendars)
{
    public async Task<SessionResponse> DescribeAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().Where(u => u.Id == userId)
            .Select(u => new { u.Username, u.Email, Language = u.Profile == null ? null : u.Profile.Language }).SingleAsync(cancellationToken);
        var calendar = await calendars.ForAsync(userId, cancellationToken);
        return new SessionResponse(userId, user.Username, user.Email, calendar.IanaZoneId,
            await AthleteSetup.IsCompleteAsync(db, userId, cancellationToken), user.Language);
    }
}
