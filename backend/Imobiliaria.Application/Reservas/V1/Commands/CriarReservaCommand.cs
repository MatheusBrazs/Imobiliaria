using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Reservas.V1.Commands;

public class CriarReservaCommand : CommandBase<CriarReservaCommand>
{
    public Guid ClienteId { get; }
    public Guid ApartamentoId { get; }
}
