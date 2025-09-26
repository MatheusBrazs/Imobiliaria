using Imobiliaria.Application.Base;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Clientes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Clientes.V1.Commands.Atualizar;

public class AtualizarClienteCommandHandler : HandlerBase<AtualizarClienteCommand>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AtualizarClienteCommandHandler> _logger;

    public AtualizarClienteCommandHandler(IClienteRepository clienteRepository, IUnitOfWork unitOfWork, ILogger<AtualizarClienteCommandHandler> logger)
    {
        _clienteRepository = clienteRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(AtualizarClienteCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Atualizando cliente {@Cliente}", command);

        var cliente = await _clienteRepository.FindAsync(command.Id);
        if (cliente is null)
        {
            Result.AddError(ErrorCatalog.Cliente.IdNaoEncontrado, StatusCodes.Status404NotFound, "id");

            return Result;
        }

        cliente.AtualizarCliente(command.Nome, command.Email);

        await _clienteRepository.UpdateAsync(cliente);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Cliente atualizado com sucesso Id={ClienteId}", cliente.Id);

        return Result;
    }
}
