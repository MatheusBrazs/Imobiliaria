namespace Imobiliaria.Application.Reservas.V1.Queries;

public class ListarReservasQueryResponse
{
    public Guid Id { get; }
    public Guid ApartamentoId { get; }
    public Guid ClienteId { get; }

    public ListarReservasQueryResponse(Guid id, Guid apartamentoId, Guid clienteId)
    {
        Id = id;
        ApartamentoId = apartamentoId;
        ClienteId = clienteId;
    }
}
