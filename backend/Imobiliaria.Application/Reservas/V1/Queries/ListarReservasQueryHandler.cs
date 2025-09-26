using Imobiliaria.Application.Base;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Reservas;
using System.Linq.Expressions;

namespace Imobiliaria.Application.Apartamentos.V1.Queries;

public class ListarReservasQueryHandler : HandlerBase<ListarReservasQuery>
{
    private readonly IReservaRepository _reservaRepository;

    public ListarReservasQueryHandler(IReservaRepository reservaRepository)
    {
        _reservaRepository = reservaRepository;
    }

    public override async Task<Result> Handle(ListarReservasQuery query, CancellationToken cancellationToken)
    {
        var requestPaginated = new Paginacao<Reserva>()
        {
            TamanhoPagina = query.TamanhoPagina,
            NumeroPagina = query.NumeroPagina
        };

        var reservas = await _reservaRepository.GetReservaPaginated(EvaluateConditions(query), requestPaginated);

        Result.Data = new Paginacao<ListarReservasQueryResponse>(reservas.TamanhoPagina,
            reservas.NumeroPagina,
            reservas.TotalItens,
            reservas.TotalPaginas)
        {
            PaginacaoData = reservas
                    .PaginacaoData
                    .Select(x => new ListarReservasQueryResponse(x.Id, x.ApartamentoId, x.Cliente.Cpf))
        };

        return Result;
    }

    private static IEnumerable<Expression<Func<Reserva, bool>>> EvaluateConditions(ListarReservasQuery query)
    {
        var predicates = new List<Expression<Func<Reserva, bool>>>();

        if (!string.IsNullOrEmpty(query.Cpf))
            predicates.Add(x => query.Cpf == x.Cliente.Cpf);

        return predicates.ToArray();
    }
}
