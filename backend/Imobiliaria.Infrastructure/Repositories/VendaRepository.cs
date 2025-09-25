using Imobiliaria.Domain.Entities.Vendas;
using Imobiliaria.Infrastructure.Repositories.Base;

namespace Imobiliaria.Infrastructure.Repositories
{
    public class VendaRepository : RepositoryBase<ApplicationDbContext, Venda>, IVendaRepository
    {
        public VendaRepository(ApplicationDbContext context) : base(context) { }
    }
}
