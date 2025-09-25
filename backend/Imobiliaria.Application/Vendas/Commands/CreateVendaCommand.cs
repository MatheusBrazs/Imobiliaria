using Imobiliaria.Application.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Infrastructure;
using Imobiliaria.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Imobiliaria.Application.Commands.Vendas;

public record CreateVendaCommand(int ClienteId, int ApartamentoId, decimal Valor) : IRequest<Result<Venda>>;

public class CreateVendaHandler : IRequestHandler<CreateVendaCommand, Result<Venda>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger _logger;

    public CreateVendaHandler(ApplicationDbContext context)
    {
        _context = context;
        _logger = Log.ForContext<CreateVendaHandler>();
    }

    public async Task<Result<Venda>> Handle(CreateVendaCommand request, CancellationToken cancellationToken)
    {
        var apto = await _context.Apartamentos.FirstOrDefaultAsync(a => a.Id == request.ApartamentoId, cancellationToken);
        if (apto is null || apto.Status == "Vendido")
        {
            _logger.Warning("Tentativa de venda falhou. Apartamento {Id} não disponível", request.ApartamentoId);
            return Result<Venda>.Fail("Apartamento não disponível para venda.");
        }

        var venda = new Venda
        {
            ClienteId = request.ClienteId,
            ApartamentoId = request.ApartamentoId,
            DataVenda = DateTime.UtcNow,
            Valor = request.Valor
        };

        apto.Status = "Vendido";
        _context.Vendas.Add(venda);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.Information("Venda registrada com sucesso para Cliente {ClienteId} no Apartamento {ApartamentoId}", request.ClienteId, request.ApartamentoId);

        return Result<Venda>.Ok(venda);
    }
}
