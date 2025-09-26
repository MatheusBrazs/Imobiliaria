namespace Imobiliaria.Domain.Base
{
    public interface IUnitOfWork
    {
        Task SaveAsync();
    }
}
