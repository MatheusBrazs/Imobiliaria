namespace Imobiliaria.Application.Clientes.V1.Queries;

public class ListarClientesQueryResponse
{
    public Guid Id { get; }
    public string Nome { get; }
    public string Email { get; }
    public string Cpf { get; }

    public ListarClientesQueryResponse(Guid id, string nome, string email, string cpf)
    {
        Id = id;
        Nome = nome;
        Email = email;
        Cpf = cpf;
    }
}
