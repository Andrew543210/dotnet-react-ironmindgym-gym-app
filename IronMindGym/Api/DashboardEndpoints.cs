using IronMindGym.Contracts;

namespace IronMindGym.Api;

public static class DashboardEndpoints
{
    public static void MapDashboard(this IEndpointRouteBuilder api)
    {
        var overview = api.MapGroup("").WithTags("Overview");
        overview.MapGet("/dashboard", Overview);
    }

    private static Task<DashboardResponse> Overview(CurrentUser me, DashboardService dashboard, CancellationToken cancellationToken) =>
        dashboard.BuildAsync(me.Id, cancellationToken);
}
