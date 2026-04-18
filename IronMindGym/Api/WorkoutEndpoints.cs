using IronMindGym.Contracts;

namespace IronMindGym.Api;

public static class WorkoutEndpoints
{
    public static void MapWorkouts(this IEndpointRouteBuilder api)
    {
        var workouts = api.MapGroup("/workouts").WithTags("Workouts");
        workouts.MapPost("", Save).LimitWorkoutSize();
    }

    private static async Task<SavedWorkoutResponse> Save(SaveWorkoutRequest request, CurrentUser me, WorkoutLoggingService logging, CancellationToken cancellationToken) =>
        new(await logging.SaveAsync(me.Id, request, cancellationToken));
}
