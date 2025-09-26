using Imobiliaria.Application.Base;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Atualizar;

public class AtualizarApartamentoCommandHandler : HandlerBase<AtualizarApartamentoCommand>
{
    private readonly IApartamentoRepository _apartamentoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AtualizarApartamentoCommandHandler> _logger;

    public AtualizarApartamentoCommandHandler(IApartamentoRepository apartamentoRepository, IUnitOfWork unitOfWork, ILogger<AtualizarApartamentoCommandHandler> logger)
    {
        _apartamentoRepository = apartamentoRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(AtualizarApartamentoCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Atualizando apartamento {@Apartamento}", command);

        var apartamento = await _apartamentoRepository.FindAsync(command.Id);
        if (apartamento is null)
        {
            Result.AddError(ErrorCatalog.Apartamento.IdNaoEncontrado, StatusCodes.Status404NotFound, "id");

            return Result;
        }

        apartamento.AtulizarApartamento(command.Numero, command.Bloco);

        await _apartamentoRepository.UpdateAsync(apartamento);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Apartamento atualizado com sucesso Id={ApartamentoId}", apartamento.Id);

        return Result;
    }
}
