using Imobiliaria.Application.Base;
using Imobiliaria.Application.Clientes.V1.Commands;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Domain.Entities.Vendas;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Vendas.V1.Commands;

public class CriarVendaCommandHandler : HandlerBase<CriarVendaCommand>
{
    private readonly IVendaRepository _vendaRepository;
    private readonly IReservaRepository _reservaRepository;
    private readonly IApartamentoRepository _apartamentoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CriarVendaCommandHandler> _logger;

    public CriarVendaCommandHandler(IVendaRepository vendaRepository, 
        IReservaRepository reservaRepository,
        IApartamentoRepository apartamentoRepository,
        IUnitOfWork unitOfWork, 
        ILogger<CriarVendaCommandHandler> logger)
    {
        _vendaRepository = vendaRepository;
        _reservaRepository = reservaRepository;
        _apartamentoRepository = apartamentoRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(CriarVendaCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processando venda a partir da ReservaId={ReservaId}", request.ReservaId);

        var reserva = await _reservaRepository.FindAsync(request.ReservaId);
        if (reserva == null)
        {
            _logger.LogWarning("Tentativa de finalizar venda falhou: ReservaId={ReservaId} não encontrada", request.ReservaId);
            throw new Exception("Reserva não encontrada");
        }

        var venda = new Venda
        {
            ClienteId = reserva.ClienteId,
            ApartamentoId = reserva.ApartamentoId,
            Valor = request.Valor
        };
        await _vendaRepository.AddAsync(venda);
        
        var apartamento = await _apartamentoRepository.FindAsync(reserva.ApartamentoId);
        if (apartamento != null)
        {
            apartamento.Status = StatusApartamento.Vendido;
            await _apartamentoRepository.UpdateAsync(apartamento);
        }

        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Venda finalizada com sucesso VendaId={VendaId}, ApartamentoId={ApartamentoId}, ClienteId={ClienteId}",
            venda.Id, venda.ApartamentoId, venda.ClienteId);

        Result.Data = new CriarVendaCommandResponse(venda.Id);

        return Result;
    }
}
