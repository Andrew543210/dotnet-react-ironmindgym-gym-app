using IronMindGym.Localization;
using Microsoft.AspNetCore.Antiforgery;

namespace IronMindGym.Hosting;

public static class CsrfProtection
{
    public const string HeaderName = "X-CSRF-TOKEN";
    public const string ProblemType = "urn:ironmind:problem:csrf-token";

    // The browser sends the session cookie by itself, so every change must also carry the antiforgery token.
    public static IApplicationBuilder UseCsrfProtection(this IApplicationBuilder app) => app.Use(async (context, next) =>
    {
        var method = context.Request.Method;
        var readOnly = HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);
        var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
        if (readOnly || await antiforgery.IsRequestValidAsync(context))
        {
            await next(context);
            return;
        }
        await Results.Problem(statusCode: StatusCodes.Status400BadRequest, type: ProblemType,
            title: ServerMessages.Translate(ServerMessages.UnverifiedRequest)).ExecuteAsync(context);
    });
}
