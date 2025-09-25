namespace Imobiliaria.Domain.Entities;

public class Venda
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int ApartamentoId { get; set; }
    public DateTime DataVenda { get; set; }
    public decimal Valor { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public Apartamento Apartamento { get; set; } = null!;
}
