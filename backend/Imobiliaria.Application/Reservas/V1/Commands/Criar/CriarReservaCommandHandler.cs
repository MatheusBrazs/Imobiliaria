using Imobiliaria.Application.Base;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Clientes;
using Imobiliaria.Domain.Entities.Reservas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Reservas.V1.Commands.Criar;

public class CriarReservaCommandHandler : HandlerBase<CriarReservaCommand>
{
    private readonly IReservaRepository _reservaRepository;
    private readonly IApartamentoRepository _apartamentoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CriarReservaCommandHandler> _logger;

    public CriarReservaCommandHandler(IReservaRepository reservaRepository, 
        IApartamentoRepository apartamentoRepository, 
        IClienteRepository clienteRepository, 
        IUnitOfWork unitOfWork, 
        ILogger<CriarReservaCommandHandler> logger)
    {
        _reservaRepository = reservaRepository;
        _apartamentoRepository = apartamentoRepository;
        _clienteRepository = clienteRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(CriarReservaCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando criação de reserva para ClienteId={ClienteId}, ApartamentoId={ApartamentoId}",
            command.ClienteId, command.ApartamentoId);

        var apartamento = await _apartamentoRepository.FindAsync(command.ApartamentoId);
        if (apartamento is null)
        {
            Result.AddError(ErrorCatalog.Apartamento.IdNaoEncontrado, StatusCodes.Status404NotFound, "id");

            return Result;
        }

        var cliente = await _clienteRepository.FindAsync(command.ClienteId);
        if (cliente is null)
        {
            Result.AddError(ErrorCatalog.Cliente.IdNaoEncontrado, StatusCodes.Status404NotFound);

            return Result;
        }

        var reserva = new Reserva(command.ClienteId, command.ApartamentoId);
        await _reservaRepository.AddAsync(reserva);

        apartamento.ReservarApartamento();
        await _apartamentoRepository.UpdateAsync(apartamento);

        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Reserva criada com sucesso ReservaId={ReservaId}", reserva.Id);

        Result.Data = new CriarReservaCommandResponse(reserva.Id);

        return Result;
    }
}
