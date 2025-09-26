using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Deletar;

public class DeletarReservaCommand : CommandBase<DeletarReservaCommand>
{
    public Guid Id { get; }

    public DeletarReservaCommand(Guid id)
    {
        Id = id;
    }
}