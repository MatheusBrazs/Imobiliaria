using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Clientes.V1.Queries;

public class ListarClientesQuery : QueryBase<ListarClientesQuery>
{
    public string Nome { get; }
    public string Email { get; }

    public ListarClientesQuery(string nome, string email)
    {
        Nome = nome;
        Email = email;
    }

    public ListarClientesQuery WithPaginated(int pageSize, int pageNumber)
    {
        NumeroPagina = pageNumber;
        TamanhoPagina = pageSize > 10 ? 10 : pageSize;

        return this;
    }
}
