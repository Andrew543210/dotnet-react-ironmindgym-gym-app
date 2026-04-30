using IronMindGym.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class ProfileEndpoints
{
    public static void MapProfile(this IEndpointRouteBuilder api)
    {
        var profile = api.MapGroup("/profile").WithTags("Profile");
        profile.MapPut("/language", SaveLanguage);
    }

    private static async Task<NoContent> SaveLanguage(LanguageRequest request, CurrentUser me, ProfileSettingsService settings, CancellationToken cancellationToken)
    {
        await settings.SaveLanguageAsync(me.Id, request.Language!.Value, cancellationToken);
        return TypedResults.NoContent();
    }
}
