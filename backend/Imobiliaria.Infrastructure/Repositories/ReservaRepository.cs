using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Infrastructure.Repositories.Base;

namespace Imobiliaria.Infrastructure.Repositories
{
    public class ReservaRepository : RepositoryBase<ApplicationDbContext, Reserva>, IReservaRepository
    {
        public ReservaRepository(ApplicationDbContext context) : base(context) { }
    }
}
