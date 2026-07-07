using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class NutritionEndpoints
{
    public static void MapNutrition(this IEndpointRouteBuilder api)
    {
        var nutrition = api.MapGroup("/nutrition").WithTags("Nutrition");
        nutrition.MapGet("", Day);
        nutrition.MapPut("/days/{date}", SaveDay);
        nutrition.MapDelete("/days/{date}", DeleteDay);
    }

    private static Task<NutritionDay> Day(DateOnly? date, CurrentUser me, NutritionJournalService journal, CancellationToken cancellationToken) =>
        journal.DayAsync(me.Id, date, cancellationToken);

    private static async Task<NoContent> SaveDay(DateOnly date, NutritionEntryRequest request,
        CurrentUser me, NutritionJournalService journal, CancellationToken cancellationToken)
    {
        await journal.SaveAsync(me.Id, date, request, cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteDay(DateOnly date, CurrentUser me, NutritionJournalService journal, CancellationToken cancellationToken) =>
        await journal.DeleteAsync(me.Id, date, cancellationToken) ? TypedResults.NoContent() : TypedResults.NotFound();
}
