using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Reservas.V1.Commands.Criar;

public class CriarReservaCommand : CommandBase<CriarReservaCommand>
{
    public Guid ClienteId { get; }
    public Guid ApartamentoId { get; }

    public CriarReservaCommand(Guid clienteId, Guid apartamentoId)
    {
        ClienteId = clienteId;
        ApartamentoId = apartamentoId;
    }
}
