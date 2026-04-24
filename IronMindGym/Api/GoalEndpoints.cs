using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class GoalEndpoints
{
    public static void MapGoals(this IEndpointRouteBuilder api)
    {
        var goals = api.MapGroup("/goals").WithTags("Goals");
        goals.MapGet("", List);
        goals.MapPost("", Create);
        goals.MapPut("/{id:int}/completed", SetCompleted);
        goals.MapDelete("/{id:int}", Delete);
    }

    private static Task<List<GoalResponse>> List(CurrentUser me, GoalService goals, CancellationToken cancellationToken) =>
        goals.ListAsync(me.Id, cancellationToken);

    private static async Task<NoContent> Create(GoalRequest request, CurrentUser me, GoalService goals, CancellationToken cancellationToken)
    {
        await goals.CreateAsync(me.Id, request.Title, request.Deadline, cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> SetCompleted(int id, GoalCompletionRequest request,
        CurrentUser me, GoalService goals, CancellationToken cancellationToken) =>
        await goals.SetCompletedAsync(me.Id, id, request.Completed, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static async Task<Results<NoContent, NotFound>> Delete(int id, CurrentUser me, GoalService goals, CancellationToken cancellationToken) =>
        await goals.DeleteAsync(me.Id, id, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();
}
