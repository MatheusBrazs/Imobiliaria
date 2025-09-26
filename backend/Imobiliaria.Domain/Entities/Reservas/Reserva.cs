using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Clientes;

namespace Imobiliaria.Domain.Entities.Reservas;

public class Reserva : EntityBase<Reserva>
{
    public Guid ClienteId { get; private set; }
    public Guid ApartamentoId { get; private set; }
    public DateTime DataReserva { get; private set; } = DateTime.Now;

    public Cliente Cliente { get; private set; }
    public Apartamento Apartamento { get; private set; }

    public Reserva(Guid clienteId, Guid apartamentoId)
    {
        ClienteId = clienteId;
        ApartamentoId = apartamentoId;
    }
}
