using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Imobiliaria.Infrastructure.Repositories
{
    public class ReservaRepository : RepositoryBase<ApplicationDbContext, Reserva>, IReservaRepository
    {
        public ReservaRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Paginacao<Reserva>> GetReservaPaginated(IEnumerable<Expression<Func<Reserva, bool>>> predicates,
            Paginacao<Reserva> paginate)
        {

            var queryableValue = GetDbSetQuery()
                .AsQueryable();

            foreach (var predicate in predicates)
            {
                queryableValue = queryableValue.Where(predicate);
            }

            //total items
            paginate.TotalItens = await queryableValue.LongCountAsync();

            //Pagination and result
            var values = await queryableValue
                .OrderBy(x => x.Cliente.Nome)
                .Skip(paginate.GetSkip())
                .Take(paginate.TamanhoPagina)
                .ToListAsync();

            paginate.PaginacaoData = values;
            paginate.TotalPaginas = paginate.GetTotalPaginas();

            return paginate;
        }
    }
}
