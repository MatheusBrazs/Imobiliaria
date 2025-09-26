using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Clientes.V1.Commands.Criar;

public class CriarClienteCommand : CommandBase<CriarClienteCommand>
{
    public string Nome { get; }
    public string Email { get; }
    public string Cpf { get; }

    public CriarClienteCommand(string nome, string email, string cpf)
    {
        Nome = nome;
        Email = email;
        Cpf = cpf;
    }
}