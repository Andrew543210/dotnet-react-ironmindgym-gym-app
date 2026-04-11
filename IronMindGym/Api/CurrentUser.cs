namespace IronMindGym.Api;

// The signed-in athlete, as a parameter of an endpoint.
public sealed record CurrentUser(int Id)
{
    public static ValueTask<CurrentUser> BindAsync(HttpContext context) => ValueTask.FromResult(new CurrentUser(
        context.User.GetUserId() ?? throw new InvalidOperationException("This endpoint requires a signed-in user.")));
}
