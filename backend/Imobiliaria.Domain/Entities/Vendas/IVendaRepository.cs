using Imobiliaria.Domain.Base;
using System.Linq.Expressions;

namespace Imobiliaria.Domain.Entities.Vendas
{
    public interface IVendaRepository : IRepositoryBase<Venda>
    {
        Task<Paginacao<Venda>> GetVendaPaginated(IEnumerable<Expression<Func<Venda, bool>>> predicates,
                                                Paginacao<Venda> paginate);
    }
}
