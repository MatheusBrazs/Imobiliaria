using Imobiliaria.Application.Base;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Clientes;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Application.Clientes.V1.Commands;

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

    public override async Task<Result> Handle(CriarClienteCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Criando cliente {@Cliente}", request);

        var cliente = new Cliente { Nome = request.Nome, Email = request.Email };
        await _clienteRepository.AddAsync(cliente);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Cliente criado com sucesso Id={ClienteId}", cliente.Id);

        Result.Data = new CriarClienteCommandResponse(cliente.Id);

        return Result;
    }
}
