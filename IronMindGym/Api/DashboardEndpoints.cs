using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class DashboardEndpoints
{
    public static void MapDashboard(this IEndpointRouteBuilder api)
    {
        var overview = api.MapGroup("").WithTags("Overview");
        overview.MapGet("/dashboard", Overview);
        overview.MapGet("/feed/{id:int}", FeedItem);
    }

    private static Task<DashboardResponse> Overview(CurrentUser me, DashboardService dashboard, CancellationToken cancellationToken) =>
        dashboard.BuildAsync(me.Id, cancellationToken);

    private static async Task<Results<Ok<DashboardResearchItem>, NotFound>> FeedItem(int id, DashboardService dashboard, CancellationToken cancellationToken) =>
        await dashboard.ResearchNoteAsync(id, cancellationToken) is { } note ? TypedResults.Ok(note) : TypedResults.NotFound();
}
