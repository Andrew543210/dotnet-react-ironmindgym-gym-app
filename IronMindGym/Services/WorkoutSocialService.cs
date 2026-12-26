using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class WorkoutSocialService(IronMindDbContext db, TimeProvider clock, FriendshipService friendships, WorkoutHistoryService history)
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

    public async Task<bool> SetLikeAsync(int viewerId, int ownerId, int sessionId, bool like, CancellationToken cancellationToken)
    {
        // The owner may be deleting the workout or the friendship, so both are checked under the lock of both athletes.
        await using var transaction = await WriteLock.BeginForAthletesAsync(db, [viewerId, ownerId], cancellationToken);
        var mayLike = viewerId != ownerId && await friendships.AreFriendsAsync(viewerId, ownerId, cancellationToken);
        if (!mayLike || !await SessionExistsAsync(ownerId, sessionId, cancellationToken))
            return false;
        var existing = await db.ActivityLikes.FirstOrDefaultAsync(x => x.WorkoutSessionId == sessionId && x.UserId == viewerId, cancellationToken);
        if (like && existing is null)
            db.ActivityLikes.Add(new ActivityLike { WorkoutSessionId = sessionId, UserId = viewerId, CreatedAt = clock.UtcNow() });
        else if (!like && existing is not null)
            db.ActivityLikes.Remove(existing);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> AddCommentAsync(int viewerId, int ownerId, int sessionId, string? text, CancellationToken cancellationToken)
    {
        await using var transaction = await WriteLock.BeginForAthletesAsync(db, [viewerId, ownerId], cancellationToken);
        var mayComment = viewerId == ownerId || await friendships.AreFriendsAsync(viewerId, ownerId, cancellationToken);
        if (!mayComment || !await SessionExistsAsync(ownerId, sessionId, cancellationToken))
            return false;
        var comment = (text ?? string.Empty).Trim();
        if (comment.Length > MaxCommentLength)
            throw new DomainValidationException($"Comments are limited to {MaxCommentLength} characters.", nameof(CommentRequest.Text));
        if (comment.Length == 0)
            throw new DomainValidationException("Write a comment first.", nameof(CommentRequest.Text));
        db.FriendComments.Add(new FriendComment { WorkoutSessionId = sessionId, AuthorId = viewerId, Text = comment, CreatedAt = clock.UtcNow() });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private Task<bool> SessionExistsAsync(int ownerId, int sessionId, CancellationToken cancellationToken) =>
        db.WorkoutSessions.AnyAsync(s => s.Id == sessionId && s.UserId == ownerId, cancellationToken);
}
