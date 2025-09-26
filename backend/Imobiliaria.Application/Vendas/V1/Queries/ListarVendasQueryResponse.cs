namespace Imobiliaria.Application.Vendas.V1.Queries;

public class ListarVendasQueryResponse
{
    public Guid Id { get; }
    public Guid ApartamentoId { get; }
    public Guid ClienteId { get; }

    public ListarVendasQueryResponse(Guid id, Guid apartamentoId, Guid clienteId)
    {
        Id = id;
        ApartamentoId = apartamentoId;
        ClienteId = clienteId;
    }
}
