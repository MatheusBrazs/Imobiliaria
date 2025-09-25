using Imobiliaria.Domain.Base;
using System.Linq.Expressions;

namespace Imobiliaria.Domain.AggregatesModel.ValueAggreate
{
    public interface IValueRepository : IRepositoryBase<Value>
    {
        Task<bool> IsCodeDuplicate(string code);
        Task<Value> GetValueByIdAsync(Guid id);
        Task<IEnumerable<Value>> GetValuesAsync(string code, string description);

        Task<Paginacao<Value>> GetValuePaginated(IEnumerable<Expression<Func<Value, bool>>> predicates,
                                                Paginacao<Value> paginate);
    }
}
