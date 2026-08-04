using IronMindGym.Contracts;

namespace IronMindGym.Api;

public static class StatisticsEndpoints
{
    public static void MapStatistics(this IEndpointRouteBuilder api)
    {
        var statistics = api.MapGroup("").WithTags("Statistics");
        statistics.MapGet("/statistics", Summary);
        statistics.MapGet("/statistics/records", Records);
    }

    private static Task<TrainingStatistics> Summary(CurrentUser me, StatisticsService statistics, CancellationToken cancellationToken) =>
        statistics.BuildAsync(me.Id, cancellationToken);

    private static Task<List<PersonalRecordItem>> Records(CurrentUser me, StatisticsService statistics, CancellationToken cancellationToken) =>
        statistics.RecordsAsync(me.Id, cancellationToken);
}
