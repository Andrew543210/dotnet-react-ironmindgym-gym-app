using System.Security.Claims;
using IronMindGym.Contracts;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class SessionEndpoints
{
    public static void MapSession(this IEndpointRouteBuilder api)
    {
        var session = api.MapGroup("/session").WithTags("Session").AllowAnonymous();
        session.MapGet("", Current);
        session.MapGet("/csrf", Csrf);
    }

    private static async Task<Results<Ok<SessionResponse>, NoContent>> Current(ClaimsPrincipal user, AccountService accounts, CancellationToken cancellationToken) =>
        user.GetUserId() is int userId ? TypedResults.Ok(await accounts.DescribeAsync(userId, cancellationToken)) : TypedResults.NoContent();

    private static CsrfTokenResponse Csrf(IAntiforgery antiforgery, HttpContext context) => new(antiforgery.GetAndStoreTokens(context).RequestToken!);
}
