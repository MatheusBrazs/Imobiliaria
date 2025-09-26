namespace Imobiliaria.Application.Vendas.V1.Commands.Criar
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
