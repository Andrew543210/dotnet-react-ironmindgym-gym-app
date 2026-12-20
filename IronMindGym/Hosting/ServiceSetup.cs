using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using IronMindGym.Data;
using IronMindGym.Localization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Hosting;

public static class ServiceSetup
{
    private const string ContentSecurityPolicy =
        "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; font-src 'self'; connect-src 'self'; " +
        "object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

    public static IServiceCollection AddIronMindServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidation();
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
        // A request that cannot be read is answered by the same handler as every other refusal.
        services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
        services.AddExceptionHandler<RefusalHandler>();
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            if (context.ProblemDetails is HttpValidationProblemDetails invalid)
                ServerMessages.TranslateErrors(invalid.Errors);
        });
        services.AddOpenApi();
        services.AddDbContext<IronMindDbContext>(options => options.UseNpgsql(
            configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException(
                "Set ConnectionStrings:DefaultConnection to a PostgreSQL database. See README for the local Docker database."),
            npgsql => npgsql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
        services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");
        services.AddSingleton<PageTemplate>();
        services.AddJournalServices();
        return services;
    }

    private static void AddJournalServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<AthleteCalendars>();
        services.AddScoped<DashboardService>();
        services.AddScoped<StatisticsService>();
        services.AddScoped<StrengthService>();
        services.AddScoped<GoalService>();
        services.AddScoped<ExerciseProgressService>();
        services.AddScoped<ProfileService>();
        services.AddScoped<ProfileSettingsService>();
        services.AddScoped<DataExportService>();
        services.AddScoped<WorkoutHistoryService>();
        services.AddScoped<WorkoutLoggingService>();
        services.AddScoped<PersonalRecordService>();
        services.AddScoped<WorkoutSocialService>();
        services.AddScoped<FriendshipService>();
        services.AddScoped<NutritionJournalService>();
        services.AddScoped<AchievementService>();
        services.AddScoped<AccountService>();
        services.AddScoped<SetupService>();
        services.AddScoped<WorkoutDraftService>();
        services.AddScoped<ExerciseCatalog>();
    }

    public static IServiceCollection AddSessionSecurity(this IServiceCollection services, IWebHostEnvironment environment)
    {
        // Development may run over plain HTTP, where a browser refuses secure cookies and the prefix that ties them to this one host.
        // A policy sets the rule, because antiforgery options that require secure cookies refuse even http://localhost.
        var (prefix, securePolicy) = environment.IsDevelopment()
            ? ("", CookieSecurePolicy.SameAsRequest) : ("__Host-", CookieSecurePolicy.Always);
        services.AddCookiePolicy(options => options.Secure = securePolicy);
        services.AddHsts(options => options.MaxAge = TimeSpan.FromDays(365));
        services.AddAntiforgery(options =>
        {
            options.HeaderName = CsrfProtection.HeaderName;
            options.Cookie.Name = $"{prefix}ironmind-csrf";
        });
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        services.AddScoped<SessionCookieEvents>();
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromDays(30);
                options.SlidingExpiration = true;
                options.Cookie.Name = $"{prefix}ironmind";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.EventsType = typeof(SessionCookieEvents);
            });
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(RateLimitPolicies.Authentication, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
        });
        return services;
    }

    // Set as the response starts, because the error handler clears the headers of a failed request.
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) => app.Use((context, next) =>
    {
        var response = context.Response;
        response.OnStarting(() =>
        {
            response.Headers.XContentTypeOptions = "nosniff";
            response.Headers.XFrameOptions = "DENY";
            response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            response.Headers.ContentSecurityPolicy = ContentSecurityPolicy;
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                response.Headers.CacheControl = "no-store";
                response.Headers["X-Robots-Tag"] = "noindex";
            }
            return Task.CompletedTask;
        });
        return next(context);
    });
}
