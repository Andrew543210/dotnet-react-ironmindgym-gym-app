using IronMindGym.Data;
using IronMindGym.Localization;
using Microsoft.AspNetCore.Diagnostics;

namespace IronMindGym.Hosting;

// Answers the refusals the services and the framework throw, in the language of the request. Anything else is a failure of
// the server: it is logged and answered by the exception handler itself.
public sealed class RefusalHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        IResult? answer = exception switch
        {
            DomainValidationException refused => Invalid(refused.Field, refused.Message),
            DomainConflictException conflict => Problem(StatusCodes.Status409Conflict, conflict.Message),
            BadHttpRequestException { StatusCode: StatusCodes.Status400BadRequest } => Invalid("", ServerMessages.InvalidInput),
            BadHttpRequestException unreadable => Problem(unreadable.StatusCode, ServerMessages.InvalidInput),
            _ when DbErrors.IsUnstorableText(exception) => Invalid("", "The text contains a character that cannot be stored."),
            _ => null
        };
        if (answer is null)
            return false;
        await answer.ExecuteAsync(httpContext);
        return true;
    }

    private static IResult Invalid(string field, string message) =>
        Results.ValidationProblem(new Dictionary<string, string[]> { [field] = [ServerMessages.Translate(message)] });

    private static IResult Problem(int status, string message) => Results.Problem(statusCode: status, title: ServerMessages.Translate(message));
}
