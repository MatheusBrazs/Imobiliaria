namespace Imobiliaria.Application.Apartamentos.V1.Commands.Criar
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
