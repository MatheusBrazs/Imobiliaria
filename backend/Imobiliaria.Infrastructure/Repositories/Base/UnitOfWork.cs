using Imobiliaria.Domain.Base;

namespace Imobiliaria.Infrastructure.Repositories.Base;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext context;

    public UnitOfWork(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task SaveAsync()
    {
        await context.SaveChangesAsync();
    }
}
