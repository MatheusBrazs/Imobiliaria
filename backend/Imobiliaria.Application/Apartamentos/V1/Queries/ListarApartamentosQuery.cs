using Imobiliaria.Application.Base;
using Imobiliaria.Domain.Entities.Apartamentos;

namespace Imobiliaria.Application.Apartamentos.V1.Queries;

public class ListarApartamentosQuery : QueryBase<ListarApartamentosQuery>
{
    public int? Numero { get; }
    public string Bloco { get; }
    public StatusApartamento? Status { get; }

    public ListarApartamentosQuery(int? numero, string bloco, StatusApartamento? status)
    {
        Numero = numero;
        Bloco = bloco;
        Status = status;
    }

    public ListarApartamentosQuery WithPaginated(int numeroPagina, int tamanhoPagina)
    {
        NumeroPagina = numeroPagina;
        TamanhoPagina = tamanhoPagina > 10 ? 10 : tamanhoPagina;

        return this;
    }
}
