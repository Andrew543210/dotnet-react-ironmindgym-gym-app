using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class WorkoutDraftEndpoints
{
    public static void MapWorkoutDraft(this IEndpointRouteBuilder api)
    {
        var draft = api.MapGroup("/workouts/draft").WithTags("Workouts");
        draft.MapGet("", Get);
        draft.MapPut("", Save).LimitWorkoutSize();
        draft.MapDelete("", Discard);
    }

    private static async Task<Results<Ok<WorkoutDraftResponse>, NoContent>> Get(CurrentUser me, WorkoutDraftService drafts, CancellationToken cancellationToken) =>
        await drafts.GetAsync(me.Id, cancellationToken) is { } draft ? TypedResults.Ok(draft) : TypedResults.NoContent();

    private static async Task<NoContent> Save(WorkoutDraftRequest request, CurrentUser me, WorkoutDraftService drafts, CancellationToken cancellationToken)
    {
        await drafts.SaveAsync(me.Id, request.DraftId!.Value, request.Content!.Value, cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<NoContent> Discard(Guid draftId, CurrentUser me, WorkoutDraftService drafts, CancellationToken cancellationToken)
    {
        await drafts.DiscardAsync(me.Id, draftId, cancellationToken);
        return TypedResults.NoContent();
    }
}
