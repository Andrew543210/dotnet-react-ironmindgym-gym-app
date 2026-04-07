using IronMindGym.Contracts;
using Microsoft.AspNetCore.Antiforgery;

namespace IronMindGym.Api;

public static class SessionEndpoints
{
    public static void MapSession(this IEndpointRouteBuilder api)
    {
        var session = api.MapGroup("/session").WithTags("Session").AllowAnonymous();
        session.MapGet("/csrf", Csrf);
    }

    private static CsrfTokenResponse Csrf(IAntiforgery antiforgery, HttpContext context) => new(antiforgery.GetAndStoreTokens(context).RequestToken!);
}
