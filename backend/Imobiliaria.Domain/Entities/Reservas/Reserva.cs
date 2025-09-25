using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Clientes;

namespace Imobiliaria.Domain.Entities.Reservas;

public class Reserva : EntityBase<Reserva>
{
    public Guid ClienteId { get; set; }
    public Guid ApartamentoId { get; set; }
    public DateTime DataReserva { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public Apartamento Apartamento { get; set; } = null!;
}
