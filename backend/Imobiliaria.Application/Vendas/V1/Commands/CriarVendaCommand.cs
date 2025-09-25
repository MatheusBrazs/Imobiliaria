using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Vendas.V1.Commands;

public class CriarVendaCommand : CommandBase<CriarVendaCommand>
{
    public Guid ReservaId { get; }
    public decimal Valor { get; }
}
