using Imobiliaria.Application.Clientes.Commands;
using Imobiliaria.Infrastructure.Persistence;
using MediatR;

namespace Imobiliaria.Application.Clientes.Queries;

public class ListarClientesQueryHandler : IRequestHandler<ListarClientesQuery, IEnumerable<ClienteDto>>
{
    private readonly ApplicationDbContext _context;

    public ListarClientesQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ClienteDto>> Handle(ListarClientesQuery request, CancellationToken cancellationToken)
    {
        return _context.Clientes.Select(c => new ClienteDto
        {
            Id = c.Id,
            Nome = c.Nome,
            Email = c.Email
        }).ToList();
    }
}
