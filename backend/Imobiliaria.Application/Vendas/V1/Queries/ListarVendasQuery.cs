using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Vendas.V1.Queries;

public class ListarVendasQuery : QueryBase<ListarVendasQuery>
{
    public string Cpf { get; }

    public ListarVendasQuery(string cpfCliente)
    {
        Cpf = cpfCliente;
    }

    public ListarVendasQuery WithPaginated(int numeroPagina, int tamanhoPagina)
    {
        NumeroPagina = numeroPagina;
        TamanhoPagina = tamanhoPagina > 10 ? 10 : tamanhoPagina;

        return this;
    }
}
