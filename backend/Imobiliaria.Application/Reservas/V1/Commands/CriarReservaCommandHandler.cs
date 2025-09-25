using Imobiliaria.Application.Base;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Reservas;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Reservas.V1.Commands;

public class CriarReservaCommandHandler : HandlerBase<CriarReservaCommand>
{
    private readonly IReservaRepository _reservaRepository;
    private readonly IApartamentoRepository _apartamentoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CriarReservaCommandHandler> _logger;

    public CriarReservaCommandHandler(IReservaRepository reservaRepository, IApartamentoRepository apartamentoRepository, IUnitOfWork unitOfWork, ILogger<CriarReservaCommandHandler> logger)
    {
        _reservaRepository = reservaRepository;
        _apartamentoRepository = apartamentoRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(CriarReservaCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando criação de reserva para ClienteId={ClienteId}, ApartamentoId={ApartamentoId}",
            request.ClienteId, request.ApartamentoId);

        var apartamento = await _apartamentoRepository.FindAsync(request.ApartamentoId);
        if (apartamento == null)
        {
            _logger.LogWarning("Tentativa de reserva de apartamento falhou: ApartamentoId={ApartamentoId} não encontrado", request.ApartamentoId);
            throw new Exception("Apartamento não encontrado");
        }

        var reserva = new Reserva { ClienteId = request.ClienteId, ApartamentoId = request.ApartamentoId };
        await _reservaRepository.AddAsync(reserva);

        apartamento.Status = StatusApartamento.Reservado;
        await _apartamentoRepository.UpdateAsync(apartamento);

        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Reserva criada com sucesso ReservaId={ReservaId}", reserva.Id);

        Result.Data = new CriarReservaCommandResponse(reserva.Id);

        return Result;
    }
}
