namespace Imobiliaria.Application.Vendas.V1.Queries;

public class ListarVendasQueryResponse
{
    public Guid Id { get; }
    public Guid ApartamentoId { get; }
    public string CpfCliente { get; }

    public ListarVendasQueryResponse(Guid id, Guid apartamentoId, string cpfCliente)
    {
        Id = id;
        ApartamentoId = apartamentoId;
        CpfCliente = cpfCliente;
    }
}
