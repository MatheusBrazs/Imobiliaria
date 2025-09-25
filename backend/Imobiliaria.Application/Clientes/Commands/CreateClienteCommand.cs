using Imobiliaria.Application.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Infrastructure.Persistence;
using MediatR;

namespace Imobiliaria.Application.Clientes.Commands;

public record CreateClienteCommand(string Nome, string Email) : IRequest<Result<Cliente>>;

public class CreateClienteHandler : IRequestHandler<CreateClienteCommand, Result<Cliente>>
{
    private readonly ApplicationDbContext _context;

    public CreateClienteHandler(ApplicationDbContext context) => _context = context;

    public async Task<Result<Cliente>> Handle(CreateClienteCommand request, CancellationToken cancellationToken)
    {
        var cliente = new Cliente { Nome = request.Nome, Email = request.Email };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Cliente>.Ok(cliente);
    }
}
