using IronMindGym.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class PageEndpoints
{
    private static readonly string[] Reading = [HttpMethods.Get, HttpMethods.Head];

    // Every address of the client opens the same page, so its routes survive a reload.
    public static void MapPages(this WebApplication app) =>
        app.MapFallback("/{*path:nonfile}", Page).WithMetadata(new HttpMethodMetadata(Reading)).AllowAnonymous().ExcludeFromDescription();

    private static async Task<Results<ContentHttpResult, NotFound>> Page(HttpContext context, PageTemplate template)
    {
        if (await template.ReadAsync(context.RequestAborted) is not { } html)
            return TypedResults.NotFound();
        context.Response.Headers.CacheControl = "no-cache";
        return TypedResults.Content(html, "text/html; charset=utf-8");
    }
}
