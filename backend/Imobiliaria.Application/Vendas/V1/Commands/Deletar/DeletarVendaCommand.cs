using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Vendas.V1.Commands.Deletar;

public class DeletarVendaCommand : CommandBase<DeletarVendaCommand>
{
    public Guid Id { get; }

    public DeletarVendaCommand(Guid id)
    {
        Id = id;
    }
}