using Imobiliaria.Application.Base;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using System.Linq.Expressions;

namespace Imobiliaria.Application.Apartamentos.V1.Queries;

public class ListarApartamentosQueryHandler : HandlerBase<ListarApartamentosQuery>
{
    private readonly IApartamentoRepository _apartamentoRepository;

    public ListarApartamentosQueryHandler(IApartamentoRepository apartamentoRepository)
    {
        _apartamentoRepository = apartamentoRepository;
    }

    public override async Task<Result> Handle(ListarApartamentosQuery request, CancellationToken cancellationToken)
    {
        var requestPaginated = new Paginacao<Apartamento>()
        {
            TamanhoPagina = request.TamanhoPagina,
            NumeroPagina = request.NumeroPagina
        };

        var apartamentos = await _apartamentoRepository.GetApartamentoPaginated(EvaluateConditions(request), requestPaginated);

        Result.Data = new Paginacao<ListarApartamentosQueryResponse>(apartamentos.TamanhoPagina,
            apartamentos.NumeroPagina,
            apartamentos.TotalItens,
            apartamentos.TotalPaginas)
        {
            PaginacaoData = apartamentos
                    .PaginacaoData
                    .Select(x => new ListarApartamentosQueryResponse(x.Id, x.Numero, x.Bloco, x.Status))
        };

        return Result;
    }

    private static IEnumerable<Expression<Func<Apartamento, bool>>> EvaluateConditions(ListarApartamentosQuery request)
    {
        var predicates = new List<Expression<Func<Apartamento, bool>>>();

        if (request.Numero.HasValue)
            predicates.Add(x => request.Numero == x.Numero);

        if (!string.IsNullOrEmpty(request.Bloco))
            predicates.Add(x => request.Bloco == x.Bloco);

        if (request.Status.HasValue)
            predicates.Add(x => request.Status == x.Status);

        return predicates.ToArray();
    }
}
