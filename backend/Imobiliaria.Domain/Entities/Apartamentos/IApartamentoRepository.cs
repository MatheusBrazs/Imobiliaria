using Imobiliaria.Domain.Base;
using System.Linq.Expressions;

namespace Imobiliaria.Domain.Entities.Apartamentos
{
    public interface IApartamentoRepository : IRepositoryBase<Apartamento>
    {
        Task<Paginacao<Apartamento>> GetApartamentoPaginated(IEnumerable<Expression<Func<Apartamento, bool>>> predicates,
                                                Paginacao<Apartamento> paginate);
    }
}
