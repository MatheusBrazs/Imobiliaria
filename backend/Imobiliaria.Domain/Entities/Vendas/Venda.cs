using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Clientes;

namespace Imobiliaria.Domain.Entities.Vendas;

public class Venda : EntityBase<Venda>
{
    public Guid ClienteId { get; private set; }
    public Guid ApartamentoId { get; private set; }
    public DateTime DataVenda { get; private set; } = DateTime.Now;
    public decimal Valor { get; private set; }

    public Cliente Cliente { get; private set; }
    public Apartamento Apartamento { get; private set; }

    public Venda(Guid clienteId, Guid apartamentoId, decimal valor)
    {
        ClienteId = clienteId;
        ApartamentoId = apartamentoId;
        Valor = valor;
    }
}
