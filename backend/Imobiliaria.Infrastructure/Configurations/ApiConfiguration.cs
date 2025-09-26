using System.Diagnostics.CodeAnalysis;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Clientes;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Domain.Entities.Vendas;
using Imobiliaria.Infrastructure.Repositories;
using Imobiliaria.Infrastructure.Repositories.Base;
using Microsoft.Extensions.DependencyInjection;

namespace Imobiliaria.Infrastructure.Configurations;

[ExcludeFromCodeCoverage]
public static class ApiConfiguration
{
    public static IServiceCollection ConfigureApiDependecies(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IApartamentoRepository, ApartamentoRepository>();
        services.AddScoped<IReservaRepository, ReservaRepository>();
        services.AddScoped<IVendaRepository, VendaRepository>();

        return services;
    }
}
