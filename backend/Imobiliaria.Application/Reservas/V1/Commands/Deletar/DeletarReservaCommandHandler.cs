using Imobiliaria.Application.Base;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Reservas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Deletar;

public class DeletarReservaCommandHandler : HandlerBase<DeletarReservaCommand>
{
    private readonly IReservaRepository _reservaRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeletarReservaCommandHandler> _logger;

    public DeletarReservaCommandHandler(IReservaRepository reservaRepository, IUnitOfWork unitOfWork, ILogger<DeletarReservaCommandHandler> logger)
    {
        _reservaRepository = reservaRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(DeletarReservaCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deletando reserva {@Reserva}", command);

        var reserva = await _reservaRepository.FindAsync(command.Id);
        if (reserva is null)
        {
            Result.AddError(ErrorCatalog.Reserva.IdNaoEncontrado, StatusCodes.Status404NotFound);

            return Result;
        }

        await _reservaRepository.RemoveAsync(reserva);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Reserva deletada com sucesso Id={ReservaId}", reserva.Id);

        return Result;
    }
}
