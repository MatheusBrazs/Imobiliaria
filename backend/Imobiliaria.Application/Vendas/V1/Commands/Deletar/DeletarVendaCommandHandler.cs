using Imobiliaria.Application.Base;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Vendas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Vendas.V1.Commands.Deletar;

public class DeletarVendaCommandHandler : HandlerBase<DeletarVendaCommand>
{
    private readonly IVendaRepository _vendaRepository;
    private readonly IApartamentoRepository _apartamentoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeletarVendaCommandHandler> _logger;

    public DeletarVendaCommandHandler(IVendaRepository vendaRepository, IApartamentoRepository apartamentoRepository, IUnitOfWork unitOfWork, ILogger<DeletarVendaCommandHandler> logger)
    {
        _vendaRepository = vendaRepository;
        _apartamentoRepository = apartamentoRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(DeletarVendaCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deletando venda {@Venda}", command);

        var venda = await _vendaRepository.FindAsync(command.Id);
        if (venda is null)
        {
            Result.AddError(ErrorCatalog.Venda.IdNaoEncontrado, StatusCodes.Status404NotFound, "id");

            return Result;
        }
        await _vendaRepository.RemoveAsync(venda);

        var apartamento = await _apartamentoRepository.FindAsync(venda.ApartamentoId);
        apartamento.ReservarApartamento();
        await _apartamentoRepository.UpdateAsync(apartamento);

        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Venda deletada com sucesso Id={VendaId}", venda.Id);

        return Result;
    }
}
