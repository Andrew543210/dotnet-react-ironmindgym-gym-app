using IronMindGym.Data;
using IronMindGym.Tests.Api;
using Microsoft.Extensions.DependencyInjection;

namespace IronMindGym.Tests.Data;

public class WriteLockTests
{
    [Fact]
    public async Task ARequestCancelledWhileWaitingForTheLockLeavesNoTransactionBehind()
    {
        using var app = new TestApplication();
        using var holderScope = app.Services.CreateScope();
        using var waiterScope = app.Services.CreateScope();
        var holder = holderScope.ServiceProvider.GetRequiredService<IronMindDbContext>();
        var waiter = waiterScope.ServiceProvider.GetRequiredService<IronMindDbContext>();
        await using var held = await WriteLock.BeginForAthleteAsync(holder, 7, CancellationToken.None);
        using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => WriteLock.BeginForAthleteAsync(waiter, 7, cancel.Token));

        Assert.Null(waiter.Database.CurrentTransaction);
    }

    // A change reads its row and then writes it, so a removal between the two would take the row away from it.
    [Fact]
    public async Task ARemovalWaitsForAChangeOfTheSameAthlete()
    {
        using var app = new TestApplication();
        using var athlete = app.Api();
        using var friend = app.Api();
        await athlete.Register("athlete");
        await friend.Register("friend");
        var (athleteId, friendId, bench) = (app.UserId("athlete"), app.UserId("friend"), app.ExerciseId("Flat Bench Press"));
        var day = $"/api/nutrition/days/{ApiClient.Iso(ApiClient.Today)}";
        await ApiClient.Ok(await athlete.Post($"/api/friends/{friendId}/request"));
        await ApiClient.Ok(await athlete.Put($"/api/progress/{bench}", new { initialValue1 = 50, initialValue2 = 8, currentValue1 = 55, currentValue2 = 8 }));
        await ApiClient.Ok(await athlete.Put(day, new { caloriesKcal = 2000, proteinG = 150, fatG = 60, carbsG = 200 }));
        var removals = new List<Task<HttpResponseMessage>>();

        await app.ExecuteAsync(async db =>
        {
            await using var change = await WriteLock.BeginForAthleteAsync(db, athleteId, CancellationToken.None);
            removals.AddRange([friend.Delete($"/api/friends/{athleteId}"), athlete.Delete($"/api/progress/{bench}"), athlete.Delete(day)]);
            await Task.Delay(300);
            Assert.All(removals, removal => Assert.False(removal.IsCompleted));
        });

        foreach (var response in await Task.WhenAll(removals))
            await ApiClient.Ok(response);
    }
}
