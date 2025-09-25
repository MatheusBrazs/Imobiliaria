namespace Imobiliaria.Application.Apartamentos.V1.Commands
{
    public class CriarApartamentoCommandResponse
    {
        public Guid Id { get; }

        public CriarApartamentoCommandResponse(Guid id)
        {
            Id = id;
        }
    }
}
