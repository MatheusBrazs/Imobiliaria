using System.Diagnostics.CodeAnalysis;
using Imobiliaria.Infrastructure.ConfigTypes;
using Imobiliaria.Infrastructure.Handlers;
using Imobiliaria.Infrastructure.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Imobiliaria.Infrastructure.Configurations;

[ExcludeFromCodeCoverage]
public static class MiddlewareConfiguration
{
    public static IServiceCollection ConfigureMiddlewares(
       this IServiceCollection services)
    {
        services.AddScoped<DefaultParams>();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }

    public static IApplicationBuilder ConfigureMiddlewares(this IApplicationBuilder app)
    {
        app.UseExceptionHandler();
        app.UseMiddleware<HttpRequestMiddleware>();
        app.UseMiddleware<HttpResponseMiddleware>();

        return app;
    }
}
