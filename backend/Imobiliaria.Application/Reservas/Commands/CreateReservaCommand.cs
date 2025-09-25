using Imobiliaria.Application.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Infrastructure;
using Imobiliaria.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Imobiliaria.Application.Reservas.Commands;

public record CreateReservaCommand(int ClienteId, int ApartamentoId) : IRequest<Result<Reserva>>;

public class CreateReservaHandler : IRequestHandler<CreateReservaCommand, Result<Reserva>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger _logger;

    public CreateReservaHandler(ApplicationDbContext context)
    {
        _context = context;
        _logger = Log.ForContext<CreateReservaHandler>();
    }

    public async Task<Result<Reserva>> Handle(CreateReservaCommand request, CancellationToken cancellationToken)
    {
        var apto = await _context.Apartamentos.FirstOrDefaultAsync(a => a.Id == request.ApartamentoId, cancellationToken);
        if (apto is null || apto.Status != "Disponível")
        {
            _logger.Warning("Tentativa de reserva falhou. Apartamento {Id} não disponível", request.ApartamentoId);
            return Result<Reserva>.Fail("Apartamento não disponível.");
        }

        var reserva = new Reserva
        {
            ClienteId = request.ClienteId,
            ApartamentoId = request.ApartamentoId,
            DataReserva = DateTime.UtcNow,
            Status = "Pendente"
        };

        apto.Status = "Reservado";
        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.Information("Reserva criada com sucesso para Cliente {ClienteId} no Apartamento {ApartamentoId}", request.ClienteId, request.ApartamentoId);

        return Result<Reserva>.Ok(reserva);
    }
}
