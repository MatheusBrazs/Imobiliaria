using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Clientes;

namespace Imobiliaria.Domain.Entities.Vendas;

public class Venda : EntityBase<Venda>
{
    public Guid ClienteId { get; set; }
    public Guid ApartamentoId { get; set; }
    public DateTime DataVenda { get; set; }
    public decimal Valor { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public Apartamento Apartamento { get; set; } = null!;
}
