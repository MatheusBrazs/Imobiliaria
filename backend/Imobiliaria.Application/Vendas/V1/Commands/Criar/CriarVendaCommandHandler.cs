using Imobiliaria.Application.Base;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Domain.Entities.Vendas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Vendas.V1.Commands.Criar;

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

    public override async Task<Result> Handle(CriarVendaCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processando venda a partir da ReservaId={ReservaId}", command.ReservaId);

        var reserva = await _reservaRepository.FindAsync(command.ReservaId);
        if (reserva is null)
        {
            Result.AddError(ErrorCatalog.Reserva.IdNaoEncontrado, StatusCodes.Status404NotFound);

            return Result;
        }

        var venda = new Venda
        {
            ClienteId = reserva.ClienteId,
            ApartamentoId = reserva.ApartamentoId,
            Valor = command.Valor
        };
        await _vendaRepository.AddAsync(venda);

        var apartamento = await _apartamentoRepository.FindAsync(reserva.ApartamentoId);
        if (apartamento is not null)
        {
            apartamento.VenderApartamento();
            await _apartamentoRepository.UpdateAsync(apartamento);
        }

        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Venda finalizada com sucesso VendaId={VendaId}, ApartamentoId={ApartamentoId}, ClienteId={ClienteId}",
            venda.Id, venda.ApartamentoId, venda.ClienteId);

        Result.Data = new CriarVendaCommandResponse(venda.Id);

        return Result;
    }
}
