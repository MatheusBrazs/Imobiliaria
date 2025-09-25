using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Clientes;
using Imobiliaria.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Imobiliaria.Infrastructure.Repositories
{
    public class ClienteRepository : RepositoryBase<ApplicationDbContext, Cliente>, IClienteRepository
    {
        public ClienteRepository(ApplicationDbContext context) : base(context) { }

        public async Task<bool> IsEmailDuplicate(string email)
        {
            return await GetDbSetQuery().AnyAsync(c => c.Email == email);
        }

        public async Task<Paginacao<Cliente>> GetClientePaginated(IEnumerable<Expression<Func<Cliente, bool>>> predicates,
            Paginacao<Cliente> paginate)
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
                .OrderBy(x => x.Nome)
                .Skip(paginate.GetSkip())
                .Take(paginate.TamanhoPagina)
                .ToListAsync();

            paginate.PaginacaoData = values;
            paginate.TotalPaginas = paginate.GetTotalPaginas();

            return paginate;
        }
    }
}
