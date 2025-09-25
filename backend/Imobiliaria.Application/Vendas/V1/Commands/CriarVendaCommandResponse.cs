namespace Imobiliaria.Application.Vendas.V1.Commands
{
    public class CriarVendaCommandResponse
    {
        public Guid Id { get; }

        public CriarVendaCommandResponse(Guid id)
        {
            Id = id;
        }
    }
}
