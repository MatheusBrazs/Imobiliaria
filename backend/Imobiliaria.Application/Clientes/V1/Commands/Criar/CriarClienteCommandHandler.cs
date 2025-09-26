using Imobiliaria.Application.Base;
using Imobiliaria.Application.Base.Error;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Clientes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Clientes.V1.Commands.Criar;

public class CriarClienteCommandHandler : HandlerBase<CriarClienteCommand>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CriarClienteCommandHandler> _logger;

    public CriarClienteCommandHandler(IClienteRepository clienteRepository, IUnitOfWork unitOfWork, ILogger<CriarClienteCommandHandler> logger)
    {
        _clienteRepository = clienteRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<Result> Handle(CriarClienteCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Criando cliente {@Cliente}", command);

        var clienteExiste = await _clienteRepository.IsCpflDuplicate(command.Cpf);
        if (clienteExiste)
        {
            Result.AddError(ErrorCatalog.Cliente.CpfJaCadastrado, StatusCodes.Status400BadRequest, "cpf");

            return Result;
        }

        var cliente = new Cliente(command.Nome, command.Email, command.Cpf);
        await _clienteRepository.AddAsync(cliente);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Cliente criado com sucesso Id={ClienteId}", cliente.Id);

        Result.Data = new CriarClienteCommandResponse(cliente.Id);

        return Result;
    }
}
