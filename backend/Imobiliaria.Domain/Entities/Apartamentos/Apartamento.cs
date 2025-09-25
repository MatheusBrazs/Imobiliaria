using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Domain.Entities.Vendas;

namespace Imobiliaria.Domain.Entities.Apartamentos;

public class Apartamento : EntityBase<Apartamento>
{
    public int Numero { get; set; }
    public string Bloco { get; set; } = string.Empty;
    public StatusApartamento Status { get; set; } = StatusApartamento.Disponivel;

    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
}

public enum StatusApartamento
{
    Disponivel = 1,
    Reservado,
    Vendido
}
