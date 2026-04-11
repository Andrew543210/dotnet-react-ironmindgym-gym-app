using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class Endpoints
{
    public static void MapApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");
        api.MapSession();
        api.MapSetup();
        api.MapFallback("/{**path}", NotFound () => TypedResults.NotFound()).AllowAnonymous();
    }
}
