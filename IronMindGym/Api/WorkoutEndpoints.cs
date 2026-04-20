using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class WorkoutEndpoints
{
    public static void MapWorkouts(this IEndpointRouteBuilder api)
    {
        var workouts = api.MapGroup("/workouts").WithTags("Workouts");
        workouts.MapPost("", Save).LimitWorkoutSize();
        workouts.MapGet("/logger", Logger);
        workouts.MapDelete("/{id:int}", Delete);
    }

    private static async Task<SavedWorkoutResponse> Save(SaveWorkoutRequest request, CurrentUser me, WorkoutLoggingService logging, CancellationToken cancellationToken) =>
        new(await logging.SaveAsync(me.Id, request, cancellationToken));

    private static Task<WorkoutLoggerResponse> Logger(CurrentUser me, WorkoutLoggingService logging, CancellationToken cancellationToken) =>
        logging.OptionsAsync(me.Id, cancellationToken);

    private static async Task<Results<NoContent, NotFound>> Delete(int id, CurrentUser me, WorkoutLoggingService logging, CancellationToken cancellationToken) =>
        await logging.DeleteAsync(me.Id, id, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();
}
