namespace Imobiliaria.Application.Reservas.V1.Commands.Criar
{
    public class CriarReservaCommandResponse
    {
        public Guid Id { get; }

        public CriarReservaCommandResponse(Guid id)
        {
            Id = id;
        }
    }
}
