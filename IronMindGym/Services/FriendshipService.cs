using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Localization;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class FriendshipService(IronMindDbContext db, AthleteCalendars calendars, AchievementService achievements)
{
    private const int SearchLimit = 20;
    private const int PreviewSize = 5;
    private const int NutritionPreviewDays = 10;
    private const string LikeEscape = @"\";

    public Task<bool> AreFriendsAsync(int userId, int otherId, CancellationToken cancellationToken) =>
        Between(userId, otherId).AsNoTracking().AnyAsync(f => f.Status == FriendshipStatus.Accepted, cancellationToken);

    public async Task<FriendsOverview> BuildIndexAsync(int userId, string? searchUsername, CancellationToken cancellationToken)
    {
        var search = (searchUsername ?? "").Trim();
        var relationships = await db.Friendships.AsNoTracking()
            .Where(f => f.User1Id == userId || f.User2Id == userId).ToListAsync(cancellationToken);
        var relatedIds = relationships.Select(f => f.User1Id == userId ? f.User2Id : f.User1Id).ToList();
        var users = db.Users.AsNoTracking().Where(u => u.Id != userId);
        users = search.Length == 0
            ? users.Where(u => relatedIds.Contains(u.Id))
            : users.Where(u => EF.Functions.ILike(u.Username, $"%{EscapeLike(search)}%", LikeEscape));
        // Only a search is cut short: the athlete's own friends and requests are always complete.
        var ordered = users.OrderBy(u => u.Username);
        var found = await (search.Length == 0 ? ordered : ordered.Take(SearchLimit)).Select(u => new { u.Id, u.Username }).ToListAsync(cancellationToken);
        var cards = found.Select(user =>
        {
            var relationship = relationships.FirstOrDefault(f => f.User1Id == user.Id || f.User2Id == user.Id);
            var pending = relationship?.Status == FriendshipStatus.Pending;
            return new FriendCard
            {
                UserId = user.Id,
                Username = user.Username,
                IsFriend = relationship?.Status == FriendshipStatus.Accepted,
                RequestReceived = pending && relationship!.RequestedByUserId != userId,
                RequestSent = pending && relationship!.RequestedByUserId == userId
            };
        }).ToList();
        var firstNutritionDay = (await calendars.ForAsync(userId, cancellationToken)).Today.AddDays(1 - NutritionPreviewDays);
        var previews = await PreviewsAsync([.. cards.Where(c => c.IsFriend).Select(c => c.UserId)], firstNutritionDay, cancellationToken);
        return new FriendsOverview { Friends = [.. cards.Select(card => previews.TryGetValue(card.UserId, out var preview) ? preview.AddTo(card) : card)] };
    }

    private sealed record Preview(
        int UserId,
        List<WorkoutSessionListItem> Workouts,
        List<NutritionLogEntry> Nutrition,
        List<FriendRecordPreview> Records,
        List<ProfileAchievement> Awards)
    {
        public FriendCard AddTo(FriendCard card) => card with
        {
            LastFiveWorkouts = Workouts,
            LastNutritionLogs = Nutrition,
            AverageKcal = Nutrition.Select(n => n.CaloriesKcal).DefaultIfEmpty(0).Average(),
            PersonalRecords = Records,
            Achievements = Awards
        };
    }

    // One query per kind of preview, however many friends there are.
    private Task<Dictionary<int, Preview>> PreviewsAsync(List<int> friendIds, DateOnly firstNutritionDay, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking().Where(u => friendIds.Contains(u.Id)).OrderBy(u => u.Id).Select(u => new Preview(
            u.Id,
            db.WorkoutSessions.Where(s => s.UserId == u.Id)
                .OrderByDescending(s => s.SessionDate).ThenByDescending(s => s.Id).Take(PreviewSize)
                .Select(WorkoutNames.ListItem).ToList(),
            db.DailyNutritions.Where(n => n.UserId == u.Id && n.Date >= firstNutritionDay)
                .OrderByDescending(n => n.Date)
                .Select(n => new NutritionLogEntry(n.Date, n.CaloriesKcal, n.ProteinG, n.FatG, n.CarbsG)).ToList(),
            db.PersonalRecords.Where(r => r.UserId == u.Id)
                .OrderByDescending(r => r.AchievedAt).ThenBy(r => r.Id).Take(PreviewSize)
                .Select(r => new FriendRecordPreview { ExerciseName = Localized.Pick(r.Exercise.Name, r.Exercise.NameUk), MaxWeightKg = r.MaxWeightKg, AchievedAt = r.AchievedAt })
                .ToList(),
            db.UserAchievements.Where(a => a.UserId == u.Id)
                .OrderByDescending(a => a.AchievedAt).ThenBy(a => a.Id).Take(PreviewSize)
                .Select(a => new ProfileAchievement(
                    Localized.Pick(a.Achievement.Name, a.Achievement.NameUk),
                    Localized.Pick(a.Achievement.ConditionDescription, a.Achievement.ConditionDescriptionUk),
                    a.AchievedAt)).ToList()))
        .ToDictionaryAsync(p => p.UserId, cancellationToken);

    // Accepts the other user's pending request when both want to connect; the lock serializes a double tap.
    public async Task<FriendRequestResult> SendRequestAsync(int userId, int otherId, CancellationToken cancellationToken)
    {
        if (userId == otherId || !await db.Users.AnyAsync(u => u.Id == otherId, cancellationToken))
            throw new DomainValidationException("Choose another registered user.");
        await using var transaction = await WriteLock.BeginForAthletesAsync(db, [userId, otherId], cancellationToken);
        var relationship = await FindAsync(userId, otherId, cancellationToken);
        FriendRequestResult result;
        if (relationship is null)
        {
            db.Friendships.Add(new Friendship { User1Id = Math.Min(userId, otherId), User2Id = Math.Max(userId, otherId), RequestedByUserId = userId });
            result = FriendRequestResult.Sent;
        }
        else if (relationship.Status == FriendshipStatus.Accepted)
        {
            result = FriendRequestResult.AlreadyConnected;
        }
        else if (relationship.RequestedByUserId == userId)
        {
            result = FriendRequestResult.AlreadyRequested;
        }
        else
        {
            relationship.Status = FriendshipStatus.Accepted;
            result = FriendRequestResult.Connected;
        }
        await db.SaveChangesAsync(cancellationToken);
        if (result == FriendRequestResult.Connected)
            await AssignFriendAwardsAsync(userId, otherId, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<bool> AcceptAsync(int userId, int otherId, CancellationToken cancellationToken)
    {
        await using var transaction = await WriteLock.BeginForAthletesAsync(db, [userId, otherId], cancellationToken);
        var relationship = await FindAsync(userId, otherId, cancellationToken);
        if (relationship?.Status == FriendshipStatus.Accepted)
            return true;
        if (relationship is null || relationship.RequestedByUserId == userId)
            return false;
        relationship.Status = FriendshipStatus.Accepted;
        await db.SaveChangesAsync(cancellationToken);
        await AssignFriendAwardsAsync(userId, otherId, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private async Task AssignFriendAwardsAsync(int userId, int otherId, CancellationToken cancellationToken)
    {
        await achievements.AwardEarnedAsync(userId, cancellationToken);
        await achievements.AwardEarnedAsync(otherId, cancellationToken);
    }

    public async Task<bool> RemoveAsync(int userId, int otherId, CancellationToken cancellationToken)
    {
        await using var transaction = await WriteLock.BeginForAthletesAsync(db, [userId, otherId], cancellationToken);
        var removed = await Between(userId, otherId).ExecuteDeleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return removed > 0;
    }

    // Usernames may contain "_", a LIKE wildcard. The escape character is named in the query,
    // because Npgsql turns escaping off for a pattern that is not a constant.
    private static string EscapeLike(string text) => text
        .Replace(LikeEscape, LikeEscape + LikeEscape, StringComparison.Ordinal)
        .Replace("%", LikeEscape + "%", StringComparison.Ordinal)
        .Replace("_", LikeEscape + "_", StringComparison.Ordinal);

    private Task<Friendship?> FindAsync(int userId, int otherId, CancellationToken cancellationToken) =>
        Between(userId, otherId).FirstOrDefaultAsync(cancellationToken);

    private IQueryable<Friendship> Between(int userId, int otherId)
    {
        var (first, second) = userId < otherId ? (userId, otherId) : (otherId, userId);
        return db.Friendships.Where(f => f.User1Id == first && f.User2Id == second);
    }
}
