using RepositoryUOF.Models;

namespace RepositoryUOF.Repositories
{
    public interface IUnitOfWork
    {
        IGenericRepository<Product> Products { get; }
        Task<int> CompleteAsync();
    }
}