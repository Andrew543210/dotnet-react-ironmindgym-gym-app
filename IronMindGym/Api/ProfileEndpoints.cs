using IronMindGym.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class ProfileEndpoints
{
    public static void MapProfile(this IEndpointRouteBuilder api)
    {
        var profile = api.MapGroup("/profile").WithTags("Profile");
        profile.MapGet("", Overview);
        profile.MapGet("/settings", Settings);
        profile.MapPut("/settings", SaveSettings);
        profile.MapPut("/password", ChangePassword).RequireRateLimiting(RateLimitPolicies.Authentication);
        profile.MapPut("/weights/{date}", LogWeight);
        profile.MapPut("/language", SaveLanguage);
    }

    private static Task<ProfileOverview> Overview(CurrentUser me, ProfileService profiles, CancellationToken cancellationToken) =>
        profiles.BuildOverviewAsync(me.Id, cancellationToken);

    private static Task<ProfileSettingsResponse> Settings(CurrentUser me, ProfileSettingsService settings, CancellationToken cancellationToken) =>
        settings.FormAsync(me.Id, cancellationToken);

    private static async Task<NoContent> SaveSettings(ProfileSettings request, CurrentUser me, ProfileSettingsService settings, CancellationToken cancellationToken)
    {
        await settings.SaveAsync(me.Id, request, cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<NoContent> ChangePassword(ChangePasswordRequest request, HttpContext context,
        CurrentUser me, AccountService accounts, CancellationToken cancellationToken)
    {
        await accounts.ChangePasswordAsync(me.Id, request, cancellationToken);
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return TypedResults.NoContent();
    }

    private static async Task<NoContent> LogWeight(DateOnly date, WeightRequest request, CurrentUser me, ProfileService profiles, CancellationToken cancellationToken)
    {
        await profiles.LogWeightAsync(me.Id, date, request.WeightKg, cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<NoContent> SaveLanguage(LanguageRequest request, CurrentUser me, ProfileSettingsService settings, CancellationToken cancellationToken)
    {
        await settings.SaveLanguageAsync(me.Id, request.Language!.Value, cancellationToken);
        return TypedResults.NoContent();
    }
}
