using System.Net;
using System.Net.Http.Json;
using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Tests.Api;

public class FriendsApiTests
{
    [Fact]
    public async Task FriendDataRequiresAnAcceptedRequestAndRemovalRevokesAccess()
    {
        using var app = new TestApplication();
        using var owner = app.Api();
        using var partner = app.Api();
        await owner.Register("owner");
        await partner.Register("partner");
        var (ownerId, partnerId) = (app.UserId("owner"), app.UserId("partner"));
        var sessionId = AddWorkout(app, ownerId);
        var route = $"/api/friends/{ownerId}/workouts/{sessionId}";

        Assert.Equal(HttpStatusCode.NotFound, (await partner.Http.GetAsync(route)).StatusCode);
        var search = await partner.Get<FriendsOverview>("/api/friends?search=OWN");
        var card = Assert.Single(search.Friends);
        Assert.Equal(("owner", false, false, false), (card.Username, card.IsFriend, card.RequestSent, card.RequestReceived));
        Assert.Empty(card.LastFiveWorkouts);

        Assert.Equal(FriendRequestResult.Sent, await Request(partner, ownerId));
        Assert.Equal(HttpStatusCode.NotFound, (await partner.Http.GetAsync(route)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await partner.Post($"/api/friends/{ownerId}/accept")).StatusCode);
        Assert.True((await owner.Get<FriendsOverview>("/api/friends")).Friends.Single().RequestReceived);

        await ApiClient.Ok(await owner.Post($"/api/friends/{partnerId}/accept"));
        var friendWorkout = await partner.Get<FriendWorkoutResponse>(route);
        Assert.Equal(("owner", "Legs day", false), (friendWorkout.FriendUsername, friendWorkout.Workout.Name, friendWorkout.Workout.IsOwner));
        Assert.Null(friendWorkout.Workout.RemainingWorkoutsThisWeek);

        await ApiClient.Ok(await owner.Delete($"/api/friends/{partnerId}"));
        Assert.Equal(HttpStatusCode.NotFound, (await partner.Http.GetAsync(route)).StatusCode);
        Assert.Empty((await partner.Get<FriendsOverview>("/api/friends")).Friends);
        Assert.Equal(HttpStatusCode.NotFound, (await partner.Delete($"/api/friends/{ownerId}")).StatusCode);
    }

    [Fact]
    public async Task SearchMatchesUnderscoresLiterally()
    {
        using var app = new TestApplication();
        using var searcher = app.Api();
        using var other = app.Api();
        using var similar = app.Api();
        await searcher.Register("searcher");
        await other.Register("iron_lifter");
        await similar.Register("ironXlifter");

        var found = await searcher.Get<FriendsOverview>("/api/friends?search=N_L");

        Assert.Equal(["iron_lifter"], found.Friends.Select(f => f.Username));
    }

    [Fact]
    public async Task EveryFriendAndRequestIsListedHoweverManyThereAre()
    {
        using var app = new TestApplication();
        using var api = app.Api();
        await api.Register();
        var userId = app.UserId("athlete");
        app.Query(db =>
        {
            var others = Enumerable.Range(1, 25).Select(n => new User
            {
                Username = $"partner{n:00}",
                Email = $"partner{n:00}@example.com",
                PasswordHash = "none"
            }).ToList();
            db.Users.AddRange(others);
            db.SaveChanges();
            db.Friendships.AddRange(others.Select(other => new Friendship
            {
                User1Id = Math.Min(userId, other.Id),
                User2Id = Math.Max(userId, other.Id),
                RequestedByUserId = other.Id,
                Status = other.Username == "partner25" ? FriendshipStatus.Pending : FriendshipStatus.Accepted
            }));
            return db.SaveChanges();
        });

        var friends = (await api.Get<FriendsOverview>("/api/friends")).Friends;

        Assert.Equal((24, 1), (friends.Count(f => f.IsFriend), friends.Count(f => f.RequestReceived)));
        Assert.Equal(20, (await api.Get<FriendsOverview>("/api/friends?search=partner")).Friends.Count);
    }

    [Fact]
    public async Task FriendCardShowsTheLatestFiveWorkoutsNewestFirst()
    {
        using var app = new TestApplication();
        using var owner = app.Api();
        using var partner = app.Api();
        await owner.Register("owner");
        await partner.Register("partner");
        await Connect(app, owner, partner);
        var ownerId = app.UserId("owner");
        var newestFirst = Enumerable.Range(1, 7).Select(day => AddWorkout(app, ownerId, DateTime.UtcNow.AddDays(-day))).ToList();

        var card = (await partner.Get<FriendsOverview>("/api/friends")).Friends.Single();

        Assert.True(card.IsFriend);
        Assert.Equal(newestFirst.Take(5), card.LastFiveWorkouts.Select(w => w.Id));
    }

    [Fact]
    public async Task RequestsInBothDirectionsConnectAndParallelRequestsKeepOneRow()
    {
        using var app = new TestApplication();
        using var first = app.Api();
        using var second = app.Api();
        await first.Register("first");
        await second.Register("second");

        var parallel = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Request(first, app.UserId("second"))));
        Assert.Equal(1, app.Query(db => db.Friendships.Count()));
        Assert.Contains(FriendRequestResult.Sent, parallel);
        Assert.Equal(FriendRequestResult.Connected, await Request(second, app.UserId("first")));
        Assert.Equal(FriendRequestResult.AlreadyConnected, await Request(second, app.UserId("first")));

        Assert.Equal(FriendshipStatus.Accepted, app.Query(db => db.Friendships.Single().Status));
        var self = await first.Post($"/api/friends/{app.UserId("first")}/request");
        Assert.Contains("Choose another registered user.", await ApiClient.Errors(self));
    }

    [Fact]
    public async Task FriendsLikeOnceAndCommentWhileTheOwnerCannotLike()
    {
        using var app = new TestApplication();
        using var owner = app.Api();
        using var partner = app.Api();
        await owner.Register("owner");
        await partner.Register("partner");
        await Connect(app, owner, partner);
        var ownerId = app.UserId("owner");
        var sessionId = AddWorkout(app, ownerId);
        var route = $"/api/friends/{ownerId}/workouts/{sessionId}";

        await ApiClient.Ok(await partner.Put($"{route}/like", new { liked = true }));
        await ApiClient.Ok(await partner.Put($"{route}/like", new { liked = true }));
        Assert.Equal(1, app.Query(db => db.ActivityLikes.Count()));
        Assert.True((await partner.Get<FriendWorkoutResponse>(route)).Workout.IsLikedByCurrentUser);
        await ApiClient.Ok(await partner.Put($"{route}/like", new { liked = false }));
        Assert.Equal(0, app.Query(db => db.ActivityLikes.Count()));
        Assert.Equal(HttpStatusCode.NotFound, (await owner.Put($"{route}/like", new { liked = true })).StatusCode);

        Assert.Equal(["Write a comment first."], await ApiClient.Errors(await partner.Post($"{route}/comments", new { text = "   " })));
        await ApiClient.Ok(await partner.Post($"{route}/comments", new { text = "Strong session" }));
        var comments = (await owner.Get<WorkoutDetailsResponse>($"/api/workouts/{sessionId}")).Comments;
        Assert.Equal(("partner", "Strong session"), (comments.Single().AuthorUsername, comments.Single().Text));

        await ApiClient.Ok(await owner.Delete($"/api/friends/{app.UserId("partner")}"));
        Assert.Equal(HttpStatusCode.NotFound, (await partner.Post($"{route}/comments", new { text = "Still here?" })).StatusCode);
        Assert.Equal(1, app.Query(db => db.FriendComments.Count()));
    }

    [Fact]
    public async Task ALikeAndACommentOnAWorkoutBeingDeletedAnswerThatItIsGone()
    {
        using var app = new TestApplication();
        using var owner = app.Api();
        using var partner = app.Api();
        await owner.Register("owner");
        await partner.Register("partner");
        await Connect(app, owner, partner);
        var ownerId = app.UserId("owner");
        var route = $"/api/friends/{ownerId}/workouts/{AddWorkout(app, ownerId)}";
        var reactions = new List<Task<HttpResponseMessage>>();

        await app.ExecuteAsync(async db =>
        {
            await using var deletion = await WriteLock.BeginForAthleteAsync(db, ownerId, CancellationToken.None);
            reactions.AddRange([partner.Put($"{route}/like", new { liked = true }), partner.Post($"{route}/comments", new { text = "Strong session" })]);
            await Task.Delay(300);
            await db.WorkoutSessions.ExecuteDeleteAsync();
            await deletion.CommitAsync();
        });

        Assert.All(await Task.WhenAll(reactions), response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
    }

    [Fact]
    public async Task RemovingAnAthleteTakesTheirFriendshipsLikesCommentsAndWorkoutsWithThem()
    {
        using var app = new TestApplication();
        using var owner = app.Api();
        using var partner = app.Api();
        using var third = app.Api();
        await owner.Register("owner");
        await partner.Register("partner");
        await third.Register("third");
        await Connect(app, owner, partner);
        // The partner is the second athlete of one pair and the requester of the other.
        Assert.Equal(FriendRequestResult.Sent, await Request(partner, app.UserId("third")));
        var (ownerId, partnerId) = (app.UserId("owner"), app.UserId("partner"));
        var ownerWorkout = $"/api/friends/{ownerId}/workouts/{AddWorkout(app, ownerId)}";
        AddWorkout(app, partnerId);
        await ApiClient.Ok(await partner.Put($"{ownerWorkout}/like", new { liked = true }));
        await ApiClient.Ok(await partner.Post($"{ownerWorkout}/comments", new { text = "Strong session" }));

        app.Query(db => db.Users.Where(u => u.Id == partnerId).ExecuteDelete());

        Assert.Equal((0, 0, 0, 0, 1), app.Query(db => (db.Friendships.Count(), db.ActivityLikes.Count(), db.FriendComments.Count(),
            db.WorkoutSessions.Count(s => s.UserId == partnerId), db.WorkoutSessions.Count())));
    }

    private static async Task Connect(TestApplication app, ApiClient owner, ApiClient partner)
    {
        Assert.Equal(FriendRequestResult.Sent, await Request(partner, app.UserId("owner")));
        await ApiClient.Ok(await owner.Post($"/api/friends/{app.UserId("partner")}/accept"));
    }

    private static async Task<FriendRequestResult> Request(ApiClient api, int userId)
    {
        var response = await api.Post($"/api/friends/{userId}/request");
        await ApiClient.Ok(response);
        return (await response.Content.ReadFromJsonAsync<FriendRequestResponse>(ApiClient.Json))!.Result;
    }

    private static int AddWorkout(TestApplication app, int userId, DateTime? date = null) => app.Query(db =>
    {
        var legs = db.SplitDays.Single(d => d.Code == "LEGS").Id;
        var session = new WorkoutSession { UserId = userId, SplitDayId = legs, SessionDate = date ?? DateTime.UtcNow.AddHours(-1), DurationMinutes = 40 };
        db.WorkoutSessions.Add(session);
        db.SaveChanges();
        return session.Id;
    });
}
