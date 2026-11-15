using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace IronMindGym.Api;

public static class Endpoints
{
    private const int MaxWorkoutBytes = 150_000;

    public static void MapApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");
        api.MapSession();
        api.MapSetup();
        api.MapDashboard();
        api.MapWorkouts();
        api.MapWorkoutDraft();
        api.MapExercises();
        api.MapProgress();
        api.MapStatistics();
        api.MapNutrition();
        api.MapGoals();
        api.MapFriends();
        api.MapProfile();
        api.MapFallback("/{**path}", NotFound () => TypedResults.NotFound()).AllowAnonymous();
    }

    public static RouteHandlerBuilder LimitWorkoutSize(this RouteHandlerBuilder endpoint) =>
        endpoint.WithMetadata(new RequestSizeLimitAttribute(MaxWorkoutBytes));
}
