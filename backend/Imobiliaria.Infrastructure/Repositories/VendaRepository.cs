using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Vendas;
using Imobiliaria.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Imobiliaria.Infrastructure.Repositories
{
    public class VendaRepository : RepositoryBase<ApplicationDbContext, Venda>, IVendaRepository
    {
        public VendaRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Paginacao<Venda>> GetVendaPaginated(IEnumerable<Expression<Func<Venda, bool>>> predicates,
            Paginacao<Venda> paginate)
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
