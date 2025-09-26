using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Atualizar;

public class AtualizarClienteCommand : CommandBase<AtualizarClienteCommand>
{
    public Guid Id { get; }
    public string Nome { get; }
    public string Email { get; }

    public AtualizarClienteCommand(Guid id, string nome, string email)
    {
        Id = id;
        Nome = nome;
        Email = email;
    }
}