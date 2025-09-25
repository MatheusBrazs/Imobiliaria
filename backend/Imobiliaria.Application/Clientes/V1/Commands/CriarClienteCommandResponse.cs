namespace Imobiliaria.Application.Clientes.V1.Commands
{
    public class CriarClienteCommandResponse
    {
        public Guid Id { get; }

        public CriarClienteCommandResponse(Guid id)
        {
            Id = id;
        }
    }
}
