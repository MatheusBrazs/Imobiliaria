using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Clientes.V1.Queries;

public class ListarClientesQuery : QueryBase<ListarClientesQuery>
{
    public string Cpf { get; }
    public string Email { get; }

    public ListarClientesQuery(string cpf, string email)
    {
        Cpf = cpf;
        Email = email;
    }

    public ListarClientesQuery WithPaginated(int numeroPagina, int tamanhoPagina)
    {
        NumeroPagina = numeroPagina;
        TamanhoPagina = tamanhoPagina > 10 ? 10 : tamanhoPagina;

        return this;
    }
}
