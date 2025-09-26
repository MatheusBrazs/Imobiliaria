using Imobiliaria.Application.Base;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Criar;

public class CriarApartamentoCommandHandler : HandlerBase<CriarApartamentoCommand>
{
    private readonly IApartamentoRepository _apartamentoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CriarApartamentoCommandHandler> _logger;

    public CriarApartamentoCommandHandler(IApartamentoRepository apartamentoRepository, IUnitOfWork unitOfWork, ILogger<CriarApartamentoCommandHandler> logger)
    {
        _apartamentoRepository = apartamentoRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(CriarApartamentoCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Criando apartamento {@Apartamento}", command);

        var apto = new Apartamento(command.Numero, command.Bloco);
        await _apartamentoRepository.AddAsync(apto);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Apartamento criado com sucesso Id={ApartamentoId}", apto.Id);

        Result.Data = new CriarApartamentoCommandResponse(apto.Id);

        return Result;
    }
}
