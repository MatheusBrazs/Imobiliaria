namespace Imobiliaria.Application.Clientes.V1.Queries;

public class ListarClientesQueryResponse
{
    public Guid Id { get; }
    public string Nome { get; }
    public string Email { get; }

    public ListarClientesQueryResponse(Guid id, string nome, string email)
    {
        Id = id;
        Nome = nome;
        Email = email;
    }
}
