using Imobiliaria.Application.Base;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Clientes;
using System.Linq.Expressions;

namespace Imobiliaria.Application.Clientes.V1.Queries;

public class ListarClientesQueryHandler : HandlerBase<ListarClientesQuery>
{
    private readonly IClienteRepository _clienteRepository;

    public ListarClientesQueryHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public override async Task<Result> Handle(ListarClientesQuery request, CancellationToken cancellationToken)
    {
        var requestPaginated = new Paginacao<Cliente>()
        {
            TamanhoPagina = request.TamanhoPagina,
            NumeroPagina = request.NumeroPagina
        };

        var clientes = await _clienteRepository.GetClientePaginated(EvaluateConditions(request), requestPaginated);

        Result.Data = new Paginacao<ListarClientesQueryResponse>(clientes.TamanhoPagina,
            clientes.NumeroPagina,
            clientes.TotalItens,
            clientes.TotalPaginas)
        {
            PaginacaoData = clientes
                    .PaginacaoData
                    .Select(x => new ListarClientesQueryResponse(x.Id, x.Nome, x.Email, x.Cpf))
        };

        return Result;
    }

    private static IEnumerable<Expression<Func<Cliente, bool>>> EvaluateConditions(ListarClientesQuery request)
    {
        var predicates = new List<Expression<Func<Cliente, bool>>>();

        if (!string.IsNullOrEmpty(request.Nome))
            predicates.Add(x => request.Nome == x.Nome);

        if (!string.IsNullOrEmpty(request.Email))
            predicates.Add(x => request.Email == x.Email);

        return predicates.ToArray();
    }
}
