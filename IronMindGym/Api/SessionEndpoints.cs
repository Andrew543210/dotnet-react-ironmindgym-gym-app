using System.Globalization;
using System.Security.Claims;
using IronMindGym.Contracts;
using IronMindGym.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class SessionEndpoints
{
    public static void MapSession(this IEndpointRouteBuilder api)
    {
        var session = api.MapGroup("/session").WithTags("Session").AllowAnonymous();
        session.MapGet("", Current);
        session.MapGet("/csrf", Csrf);
        session.MapPost("/login", Login).RequireRateLimiting(RateLimitPolicies.Authentication);
        session.MapPost("/register", Register).RequireRateLimiting(RateLimitPolicies.Authentication);
        // Without the cast a method that takes only the context counts as a RequestDelegate, whose result is dropped.
        session.MapPost("/logout", (Delegate)Logout);
    }

    private static async Task<Results<Ok<SessionResponse>, NoContent>> Current(ClaimsPrincipal user, AccountService accounts, CancellationToken cancellationToken) =>
        user.GetUserId() is int userId ? TypedResults.Ok(await accounts.DescribeAsync(userId, cancellationToken)) : TypedResults.NoContent();

    // The page compares the account with the one it shows: another tab may have signed in as somebody else.
    private static CsrfTokenResponse Csrf(IAntiforgery antiforgery, HttpContext context) =>
        new(antiforgery.GetAndStoreTokens(context).RequestToken!, context.User.GetUserId());

    private static async Task<SessionResponse> Login(LoginRequest request, HttpContext context,
        AccountService accounts, TimeProvider clock, CancellationToken cancellationToken)
    {
        var user = await accounts.AuthenticateAsync(request.Email, request.Password, cancellationToken);
        await SignIn(context, user, request.RememberMe ? clock.GetUtcNow().AddDays(30) : null);
        return await accounts.DescribeAsync(user.Id, cancellationToken);
    }

    private static async Task<SessionResponse> Register(RegisterRequest request, HttpContext context,
        AccountService accounts, CancellationToken cancellationToken)
    {
        var user = await accounts.RegisterAsync(request, cancellationToken);
        await SignIn(context, user, rememberUntil: null);
        return await accounts.DescribeAsync(user.Id, cancellationToken);
    }

    private static async Task<NoContent> Logout(HttpContext context)
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return TypedResults.NoContent();
    }

    // Without a day to remember until, the session ends together with the browser.
    private static Task SignIn(HttpContext context, User user, DateTimeOffset? rememberUntil)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
            new(SessionClaims.SecurityStamp, user.SecurityStamp)
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        return context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
        {
            IsPersistent = rememberUntil is not null,
            ExpiresUtc = rememberUntil,
            AllowRefresh = true
        });
    }
}
