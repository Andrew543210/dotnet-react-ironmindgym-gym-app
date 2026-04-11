using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class SetupEndpoints
{
    public static void MapSetup(this IEndpointRouteBuilder api)
    {
        var setup = api.MapGroup("/setup").WithTags("Setup");
        setup.MapGet("", Form);
        setup.MapPost("", Save);
    }

    private static Task<SetupFormResponse> Form(CurrentUser me, SetupService setup, CancellationToken cancellationToken) =>
        setup.FormAsync(me.Id, cancellationToken);

    private static async Task<NoContent> Save(SetupRequest request, CurrentUser me, SetupService setup, CancellationToken cancellationToken)
    {
        await setup.SaveAsync(me.Id, request, cancellationToken);
        return TypedResults.NoContent();
    }
}
