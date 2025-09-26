namespace Imobiliaria.Application.Reservas.V1.Queries;

public class ListarReservasQueryResponse
{
    public Guid Id { get; }
    public Guid ApartamentoId { get; }
    public string CpfCliente { get; }

    public ListarReservasQueryResponse(Guid id, Guid apartamentoId, string cpfCliente)
    {
        Id = id;
        ApartamentoId = apartamentoId;
        CpfCliente = cpfCliente;
    }
}
