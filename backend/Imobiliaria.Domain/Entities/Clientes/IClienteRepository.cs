using Imobiliaria.Domain.Base;
using System.Linq.Expressions;

namespace Imobiliaria.Domain.Entities.Clientes
{
    public interface IClienteRepository : IRepositoryBase<Cliente>
    {
        Task<bool> IsEmailDuplicate(string email);
        Task<Paginacao<Cliente>> GetClientePaginated(IEnumerable<Expression<Func<Cliente, bool>>> predicates,
                                                Paginacao<Cliente> paginate);
    }
}
