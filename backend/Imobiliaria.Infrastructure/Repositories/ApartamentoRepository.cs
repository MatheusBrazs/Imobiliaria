using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Imobiliaria.Infrastructure.Repositories
{
    public class ApartamentoRepository : RepositoryBase<ApplicationDbContext, Apartamento>, IApartamentoRepository
    {
        public ApartamentoRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Paginacao<Apartamento>> GetApartamentoPaginated(IEnumerable<Expression<Func<Apartamento, bool>>> predicates,
            Paginacao<Apartamento> paginate)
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
                .OrderBy(x => x.Timestamp)
                .Skip(paginate.GetSkip())
                .Take(paginate.TamanhoPagina)
                .ToListAsync();

            paginate.PaginacaoData = values;
            paginate.TotalPaginas = paginate.GetTotalPaginas();

            return paginate;
        }
    }
}
