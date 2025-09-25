using Imobiliaria.Domain.Entities.Apartamentos;

namespace Imobiliaria.Application.Apartamentos.V1.Queries;

public class ListarApartamentosQueryResponse
{
    public Guid Id { get; }
    public int Numero { get; }
    public string Bloco { get; }
    public StatusApartamento Status { get; }

    public ListarApartamentosQueryResponse(Guid id, int numero, string bloco, StatusApartamento status)
    {
        Id = id;
        Numero = numero;
        Bloco = bloco;
        Status = status;
    }
}
