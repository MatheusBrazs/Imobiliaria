using Imobiliaria.Application.Base;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Vendas;
using System.Linq.Expressions;

namespace Imobiliaria.Application.Vendas.V1.Queries;

public class ListarVendasQueryHandler : HandlerBase<ListarVendasQuery>
{
    private readonly IVendaRepository _vendaRepository;

    public ListarVendasQueryHandler(IVendaRepository vendaRepository)
    {
        _vendaRepository = vendaRepository;
    }

    public override async Task<Result> Handle(ListarVendasQuery query, CancellationToken cancellationToken)
    {
        var requestPaginated = new Paginacao<Venda>()
        {
            TamanhoPagina = query.TamanhoPagina,
            NumeroPagina = query.NumeroPagina
        };

        var vendas = await _vendaRepository.GetVendaPaginated(EvaluateConditions(query), requestPaginated);

        Result.Data = new Paginacao<ListarVendasQueryResponse>(vendas.TamanhoPagina,
            vendas.NumeroPagina,
            vendas.TotalItens,
            vendas.TotalPaginas)
        {
            PaginacaoData = vendas
                    .PaginacaoData
                    .Select(x => new ListarVendasQueryResponse(x.Id, x.ApartamentoId, x.Cliente.Cpf))
        };

        return Result;
    }

    private static IEnumerable<Expression<Func<Venda, bool>>> EvaluateConditions(ListarVendasQuery query)
    {
        var predicates = new List<Expression<Func<Venda, bool>>>();

        if (!string.IsNullOrEmpty(query.Cpf))
            predicates.Add(x => query.Cpf == x.Cliente.Cpf);

        return predicates.ToArray();
    }
}
