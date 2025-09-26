using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Clientes.V1.Commands.Deletar;

public class DeletarClienteCommand : CommandBase<DeletarClienteCommand>
{
    public Guid Id { get; }

    public DeletarClienteCommand(Guid id)
    {
        Id = id;
    }
}