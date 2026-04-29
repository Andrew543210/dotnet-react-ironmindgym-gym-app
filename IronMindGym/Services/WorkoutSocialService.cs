using IronMindGym.Contracts;
using IronMindGym.Data;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class WorkoutSocialService(IronMindDbContext db, FriendshipService friendships, WorkoutHistoryService history)
{
    public const int MaxCommentLength = 500;

    public async Task<FriendWorkoutResponse?> FriendWorkoutAsync(int viewerId, int friendId, int sessionId, CancellationToken cancellationToken)
    {
        if (!await friendships.AreFriendsAsync(viewerId, friendId, cancellationToken))
            return null;
        var details = await history.DetailsAsync(friendId, sessionId, viewerId, cancellationToken);
        if (details is null)
            return null;
        var username = await db.Users.AsNoTracking().Where(u => u.Id == friendId).Select(u => u.Username).FirstAsync(cancellationToken);
        return new FriendWorkoutResponse(username, details);
    }
}
