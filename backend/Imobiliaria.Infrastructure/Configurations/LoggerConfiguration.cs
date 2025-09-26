using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Enrichers.Span;
using System.Diagnostics.CodeAnalysis;

namespace Imobiliaria.Infrastructure.Configurations;

[ExcludeFromCodeCoverage]
public static class LoggerConfig
{
    public static IServiceCollection ConfigureLogger(this IServiceCollection services,
        IHostEnvironment environment,
        IConfiguration configuration)
    {
        var env = environment.EnvironmentName;

        var loggerConfiguration = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithEnvironmentName()
            .Enrich.WithSpan(new SpanOptions
            {
                IncludeBaggage = true,
                IncludeOperationName = true,
                IncludeTags = true,
                LogEventPropertiesNames = new SpanLogEventPropertiesNames
                {
                    SpanId = "span.id",
                    ParentId = "parent.id",
                    TraceId = "trace.id"
                }
            });

        Log.Logger = loggerConfiguration.CreateLogger();

        return services;
    }
}
