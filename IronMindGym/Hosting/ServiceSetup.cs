using IronMindGym.Data;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Hosting;

public static class ServiceSetup
{
    public static IServiceCollection AddIronMindServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<IronMindDbContext>(options => options.UseNpgsql(
            configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException(
                "Set ConnectionStrings:DefaultConnection to a PostgreSQL database. See README for the local Docker database."),
            npgsql => npgsql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
        return services;
    }
}
