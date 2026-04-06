using System.Text.Json.Serialization;
using IronMindGym.Data;
using IronMindGym.Localization;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Hosting;

public static class ServiceSetup
{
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
        services.AddDbContext<IronMindDbContext>(options => options.UseNpgsql(
            configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException(
                "Set ConnectionStrings:DefaultConnection to a PostgreSQL database. See README for the local Docker database."),
            npgsql => npgsql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
        services.AddJournalServices();
        return services;
    }

    private static void AddJournalServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<AthleteCalendars>();
    }
}
