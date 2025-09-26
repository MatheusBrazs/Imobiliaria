using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Imobiliaria.Infrastructure.Configurations;

[ExcludeFromCodeCoverage]
public static class DatabaseBootstrap
{
    public static IServiceCollection ConfigureDatabases(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextPool<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("Default"),
                b => b.MigrationsAssembly("Imobiliaria.Infrastructure")
            ));

        return services;
    }

    public static IApplicationBuilder RunMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices
                              .GetRequiredService<IServiceScopeFactory>()
                              .CreateScope();

        var context = scope.ServiceProvider
                           .GetRequiredService<ApplicationDbContext>();

        context.Database.Migrate();

        return app;
    }
}
