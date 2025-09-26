using Imobiliaria.Domain.Base;
using System.Linq.Expressions;

namespace Imobiliaria.Domain.Entities.Reservas
{
    public interface IReservaRepository : IRepositoryBase<Reserva>
    {
        Task<Paginacao<Reserva>> GetReservaPaginated(IEnumerable<Expression<Func<Reserva, bool>>> predicates,
                                                Paginacao<Reserva> paginate);
    }
}
