using Imobiliaria.Application.Apartamentos.Commands;
using Imobiliaria.Infrastructure.Persistence;
using MediatR;

namespace Imobiliaria.Application.Apartamentos.Queries;

public class ListarApartamentosQueryHandler : IRequestHandler<ListarApartamentosQuery, IEnumerable<ApartamentoDto>>
{
    private readonly ApplicationDbContext _context;

    public ListarApartamentosQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ApartamentoDto>> Handle(ListarApartamentosQuery request, CancellationToken cancellationToken)
    {
        return _context.Apartamentos.Select(a => new ApartamentoDto
        {
            Id = a.Id,
            Numero = a.Numero,
            Bloco = a.Bloco,
            Status = a.Status
        }).ToList();
    }
}
