using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Domain.Entities.Vendas;

namespace Imobiliaria.Domain.Entities.Clientes;

public class Cliente : EntityBase<Cliente>
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;

    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
}
