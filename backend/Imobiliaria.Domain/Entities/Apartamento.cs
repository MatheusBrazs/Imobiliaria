namespace Imobiliaria.Domain.Entities;

public class Apartamento
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string Bloco { get; set; } = string.Empty;
    public string Status { get; set; } = "Disponível"; // Disponível, Reservado, Vendido

    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
}
