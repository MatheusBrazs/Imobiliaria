using Imobiliaria.Application.Base;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Deletar;

public class DeletarApartamentoCommandHandler : HandlerBase<DeletarApartamentoCommand>
{
    private readonly IApartamentoRepository _apartamentoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeletarApartamentoCommandHandler> _logger;

    public DeletarApartamentoCommandHandler(IApartamentoRepository apartamentoRepository, IUnitOfWork unitOfWork, ILogger<DeletarApartamentoCommandHandler> logger)
    {
        _apartamentoRepository = apartamentoRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(DeletarApartamentoCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deletando apartamento {@Apartamento}", command);

        var apartamento = await _apartamentoRepository.FindAsync(command.Id);
        if (apartamento is null)
        {
            Result.AddError(ErrorCatalog.Apartamento.IdNaoEncontrado, StatusCodes.Status404NotFound, "id");

            return Result;
        }

        await _apartamentoRepository.RemoveAsync(apartamento);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Apartamento deletado com sucesso Id={ApartamentoId}", apartamento.Id);

        return Result;
    }
}
