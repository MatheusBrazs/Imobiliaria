using Imobiliaria.Application.Base;

namespace Imobiliaria.Application.Vendas.V1.Commands.Criar;

public class CriarVendaCommand : CommandBase<CriarVendaCommand>
{
    public Guid ReservaId { get; }
    public decimal Valor { get; }

    public CriarVendaCommand(Guid reservaId, decimal valor)
    {
        ReservaId = reservaId;
        Valor = valor;
    }
}
