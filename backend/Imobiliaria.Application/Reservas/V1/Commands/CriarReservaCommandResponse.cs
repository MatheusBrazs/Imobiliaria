namespace Imobiliaria.Application.Reservas.V1.Commands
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
