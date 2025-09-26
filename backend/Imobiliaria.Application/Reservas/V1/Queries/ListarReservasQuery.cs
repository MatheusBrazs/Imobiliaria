using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Apartamentos.V1.Queries;

public class ListarReservasQuery : QueryBase<ListarReservasQuery>
{
    public string Cpf { get; }

    public ListarReservasQuery(string cpfCliente)
    {
        Cpf = cpfCliente;
    }

    public ListarReservasQuery WithPaginated(int numeroPagina, int tamanhoPagina)
    {
        NumeroPagina = numeroPagina;
        TamanhoPagina = tamanhoPagina > 10 ? 10 : tamanhoPagina;

        return this;
    }
}
