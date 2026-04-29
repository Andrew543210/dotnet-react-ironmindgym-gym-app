using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class WorkoutEndpoints
{
    public static void MapWorkouts(this IEndpointRouteBuilder api)
    {
        var workouts = api.MapGroup("/workouts").WithTags("Workouts");
        workouts.MapGet("", History);
        workouts.MapPost("", Save).LimitWorkoutSize();
        workouts.MapGet("/logger", Logger);
        workouts.MapGet("/previous-set", PreviousSet);
        workouts.MapGet("/{id:int}", Details);
        workouts.MapDelete("/{id:int}", Delete);
        workouts.MapPost("/{id:int}/comments", AddComment);
    }

    private static Task<WorkoutHistoryResponse> History(CurrentUser me, WorkoutHistoryService history, CancellationToken cancellationToken, int page = 1) =>
        history.ListAsync(me.Id, page, cancellationToken);

    private static async Task<SavedWorkoutResponse> Save(SaveWorkoutRequest request, CurrentUser me, WorkoutLoggingService logging, CancellationToken cancellationToken) =>
        new(await logging.SaveAsync(me.Id, request, cancellationToken));

    private static Task<WorkoutLoggerResponse> Logger(CurrentUser me, WorkoutLoggingService logging, CancellationToken cancellationToken) =>
        logging.OptionsAsync(me.Id, cancellationToken);

    private static async Task<Results<Ok<PreviousSetResponse>, NoContent>> PreviousSet(int exerciseId,
        CurrentUser me, WorkoutLoggingService logging, CancellationToken cancellationToken) =>
        await logging.PreviousSetAsync(me.Id, exerciseId, cancellationToken) is { } previous ? TypedResults.Ok(previous) : TypedResults.NoContent();

    private static async Task<Results<Ok<WorkoutDetailsResponse>, NotFound>> Details(int id, CurrentUser me, WorkoutHistoryService history, CancellationToken cancellationToken) =>
        await history.DetailsAsync(me.Id, id, me.Id, cancellationToken) is { } details ? TypedResults.Ok(details) : TypedResults.NotFound();

    private static async Task<Results<NoContent, NotFound>> Delete(int id, CurrentUser me, WorkoutLoggingService logging, CancellationToken cancellationToken) =>
        await logging.DeleteAsync(me.Id, id, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static async Task<Results<NoContent, NotFound>> AddComment(int id, CommentRequest request,
        CurrentUser me, WorkoutSocialService social, CancellationToken cancellationToken) =>
        await social.AddCommentAsync(me.Id, me.Id, id, request.Text, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();
}
