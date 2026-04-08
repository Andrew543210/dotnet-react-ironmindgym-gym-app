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
        session.MapPost("/register", Register);
    }

    private static async Task<Results<Ok<SessionResponse>, NoContent>> Current(ClaimsPrincipal user, AccountService accounts, CancellationToken cancellationToken) =>
        user.GetUserId() is int userId ? TypedResults.Ok(await accounts.DescribeAsync(userId, cancellationToken)) : TypedResults.NoContent();

    private static CsrfTokenResponse Csrf(IAntiforgery antiforgery, HttpContext context) => new(antiforgery.GetAndStoreTokens(context).RequestToken!);

    private static async Task<SessionResponse> Register(RegisterRequest request, HttpContext context,
        AccountService accounts, CancellationToken cancellationToken)
    {
        var user = await accounts.RegisterAsync(request, cancellationToken);
        await SignIn(context, user);
        return await accounts.DescribeAsync(user.Id, cancellationToken);
    }

    private static Task SignIn(HttpContext context, User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture))
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        return context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { AllowRefresh = true });
    }
}
