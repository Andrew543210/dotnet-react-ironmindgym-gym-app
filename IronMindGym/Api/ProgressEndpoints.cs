using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class ProgressEndpoints
{
    public static void MapProgress(this IEndpointRouteBuilder api)
    {
        var progress = api.MapGroup("/progress").WithTags("Progress");
        progress.MapGet("", List);
        progress.MapGet("/catalog", Catalog);
        progress.MapGet("/{exerciseId:int}", Pair);
        progress.MapPut("/{exerciseId:int}", SaveResults);
        progress.MapPut("/{exerciseId:int}/current", SaveCurrent);
        progress.MapDelete("/{exerciseId:int}", Delete);
    }

    private static Task<List<ExerciseProgressEntry>> List(CurrentUser me, ExerciseProgressService progress, CancellationToken cancellationToken) =>
        progress.ListAsync(me.Id, cancellationToken);

    private static Task<List<ExerciseCatalogItem>> Catalog(ExerciseCatalog catalog, CancellationToken cancellationToken) => catalog.ItemsAsync(cancellationToken);

    private static async Task<Results<Ok<ProgressPair>, NoContent>> Pair(int exerciseId,
        CurrentUser me, ExerciseProgressService progress, CancellationToken cancellationToken) =>
        await progress.ResultsAsync(me.Id, exerciseId, cancellationToken) is { } pair ? TypedResults.Ok(pair) : TypedResults.NoContent();

    private static async Task<NoContent> SaveResults(int exerciseId, ProgressResultsRequest request,
        CurrentUser me, ExerciseProgressService progress, CancellationToken cancellationToken)
    {
        await progress.SaveResultsAsync(me.Id, exerciseId, request, cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<NoContent> SaveCurrent(int exerciseId, CurrentResultRequest request,
        CurrentUser me, ExerciseProgressService progress, CancellationToken cancellationToken)
    {
        await progress.SaveCurrentAsync(me.Id, exerciseId, request, cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> Delete(int exerciseId, CurrentUser me, ExerciseProgressService progress, CancellationToken cancellationToken) =>
        await progress.DeleteAsync(me.Id, exerciseId, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();
}
