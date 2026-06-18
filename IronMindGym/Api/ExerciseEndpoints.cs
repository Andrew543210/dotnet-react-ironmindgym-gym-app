using IronMindGym.Contracts;

namespace IronMindGym.Api;

public static class ExerciseEndpoints
{
    public static void MapExercises(this IEndpointRouteBuilder api) => api.MapGet("/exercises", Library).WithTags("Exercises");

    private static Task<ExerciseLibraryResponse> Library(ExerciseCatalog catalog, CancellationToken cancellationToken) => catalog.LibraryAsync(cancellationToken);
}
