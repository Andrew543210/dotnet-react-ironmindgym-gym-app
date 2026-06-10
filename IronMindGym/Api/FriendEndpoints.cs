using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class FriendEndpoints
{
    public static void MapFriends(this IEndpointRouteBuilder api)
    {
        var friends = api.MapGroup("/friends").WithTags("Friends");
        friends.MapGet("", Index);
        friends.MapPost("/{userId:int}/request", SendRequest);
        friends.MapPost("/{userId:int}/accept", Accept);
        friends.MapDelete("/{userId:int}", Remove);
        friends.MapGet("/{friendId:int}/progress", Progress);
        friends.MapGet("/{friendId:int}/workouts/{sessionId:int}", Workout);
        friends.MapPut("/{friendId:int}/workouts/{sessionId:int}/like", SetLike);
        friends.MapPost("/{friendId:int}/workouts/{sessionId:int}/comments", AddComment);
    }

    private static Task<FriendsOverview> Index(string? search, CurrentUser me, FriendshipService friendships, CancellationToken cancellationToken) =>
        friendships.BuildIndexAsync(me.Id, search, cancellationToken);

    private static async Task<FriendRequestResponse> SendRequest(int userId, CurrentUser me, FriendshipService friendships, CancellationToken cancellationToken) =>
        new(await friendships.SendRequestAsync(me.Id, userId, cancellationToken));

    private static async Task<Results<NoContent, NotFound>> Accept(int userId, CurrentUser me, FriendshipService friendships, CancellationToken cancellationToken) =>
        await friendships.AcceptAsync(me.Id, userId, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static async Task<Results<NoContent, NotFound>> Remove(int userId, CurrentUser me, FriendshipService friendships, CancellationToken cancellationToken) =>
        await friendships.RemoveAsync(me.Id, userId, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static async Task<Results<Ok<FriendProgressResponse>, NotFound>> Progress(int friendId,
        CurrentUser me, ExerciseProgressService progress, CancellationToken cancellationToken) =>
        await progress.OfFriendAsync(me.Id, friendId, cancellationToken) is { } friend ? TypedResults.Ok(friend) : TypedResults.NotFound();

    private static async Task<Results<Ok<FriendWorkoutResponse>, NotFound>> Workout(int friendId, int sessionId,
        CurrentUser me, WorkoutSocialService social, CancellationToken cancellationToken) =>
        await social.FriendWorkoutAsync(me.Id, friendId, sessionId, cancellationToken) is { } workout ? TypedResults.Ok(workout) : TypedResults.NotFound();

    private static async Task<Results<NoContent, NotFound>> SetLike(int friendId, int sessionId, LikeRequest request,
        CurrentUser me, WorkoutSocialService social, CancellationToken cancellationToken) =>
        await social.SetLikeAsync(me.Id, friendId, sessionId, request.Liked, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static async Task<Results<NoContent, NotFound>> AddComment(int friendId, int sessionId, CommentRequest request,
        CurrentUser me, WorkoutSocialService social, CancellationToken cancellationToken) =>
        await social.AddCommentAsync(me.Id, friendId, sessionId, request.Text, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();
}
