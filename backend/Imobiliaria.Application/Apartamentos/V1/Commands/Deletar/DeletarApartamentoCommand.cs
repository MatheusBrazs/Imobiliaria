using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Apartamentos.V1.Commands.Deletar;

public class DeletarApartamentoCommand : CommandBase<DeletarApartamentoCommand>
{
    public Guid Id { get; }

    public DeletarApartamentoCommand(Guid id)
    {
        Id = id;
    }
}