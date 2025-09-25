namespace Imobiliaria.Domain.Entities;

public class Reserva
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int ApartamentoId { get; set; }
    public DateTime DataReserva { get; set; }
    public string Status { get; set; } = "Pendente"; // Pendente, Confirmada, Cancelada

    public Cliente Cliente { get; set; } = null!;
    public Apartamento Apartamento { get; set; } = null!;
}
