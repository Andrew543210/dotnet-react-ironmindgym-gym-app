using IronMindGym.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;

namespace IronMindGym.Api;

public static class PageEndpoints
{
    private static readonly string[] Reading = [HttpMethods.Get, HttpMethods.Head];

    public static void MapPages(this WebApplication app)
    {
        var pages = app.MapGroup("").AllowAnonymous().ExcludeFromDescription();
        // A visitor of the root is asked to sign in, so both addresses are one page for a search engine.
        pages.MapMethods("/", Reading, SignIn);
        pages.MapMethods("/login", Reading, SignIn);
        pages.MapMethods("/register", Reading, Register);
        // Every other page belongs to one athlete.
        pages.MapFallback("/{*path:nonfile}", Private).WithMetadata(new HttpMethodMetadata(Reading));
        // Without it a missing file would match no endpoint, and the rule for those asks a visitor to sign in.
        pages.MapFallback("/{*path:file}", NotFound () => TypedResults.NotFound());
    }

    private static Task<Results<ContentHttpResult, NotFound>> SignIn(HttpContext context, PageTemplate template) => Show(context, template, new(
        "IronMind — training journal",
        "Log strength and cardio workouts set by set, keep nutrition and goals in one journal, and follow your records and rank with friends.",
        Address(context, "/login")));

    private static Task<Results<ContentHttpResult, NotFound>> Register(HttpContext context, PageTemplate template) => Show(context, template, new(
        "Create an account · IronMind",
        "Start a free training journal: workouts, nutrition, goals, personal records and progress shared with friends.",
        Address(context, "/register")));

    private static async Task<Results<ContentHttpResult, NotFound>> Private(HttpContext context, PageTemplate template)
    {
        context.Response.Headers["X-Robots-Tag"] = "noindex";
        return await template.ReadAsync(context.RequestAborted) is { } html ? Page(context, html) : TypedResults.NotFound();
    }

    // The canonical address and the ban on indexing are headers, not tags: the client changes pages without loading them
    // again, and a tag left from the first page would describe a wrong one.
    private static async Task<Results<ContentHttpResult, NotFound>> Show(HttpContext context, PageTemplate template, PageDescription page)
    {
        if (await template.ReadAsync(context.RequestAborted) is not { } html)
            return TypedResults.NotFound();
        context.Response.Headers.Link = $"<{page.Address.AbsoluteUri}>; rel=\"canonical\"";
        return Page(context, PageTemplate.Describe(html, page));
    }

    private static ContentHttpResult Page(HttpContext context, string html)
    {
        context.Response.Headers.CacheControl = "no-cache";
        return TypedResults.Content(html, "text/html; charset=utf-8");
    }

    private static Uri Address(HttpContext context, string path) => new($"{context.Request.Scheme}://{context.Request.Host}{path}");
}
