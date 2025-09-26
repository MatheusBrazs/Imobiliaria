using Imobiliaria.Application.Base;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Clientes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Clientes.V1.Commands.Deletar;

public class DeletarClienteCommandHandler : HandlerBase<DeletarClienteCommand>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeletarClienteCommandHandler> _logger;

    public DeletarClienteCommandHandler(IClienteRepository clienteRepository, IUnitOfWork unitOfWork, ILogger<DeletarClienteCommandHandler> logger)
    {
        _clienteRepository = clienteRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(DeletarClienteCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deletando cliente {@Cliente}", command);

        var cliente = await _clienteRepository.FindAsync(command.Id);
        if (cliente is null)
        {
            Result.AddError(ErrorCatalog.Cliente.IdNaoEncontrado, StatusCodes.Status404NotFound, "id");

            return Result;
        }

        await _clienteRepository.RemoveAsync(cliente);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Cliente deletado com sucesso Id={ClienteId}", cliente.Id);

        return Result;
    }
}
