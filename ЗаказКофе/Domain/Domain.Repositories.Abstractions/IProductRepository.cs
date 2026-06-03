using Domain;
using Domain.Repositories.Abstractions.Base;

namespace Domain.Repositories.Abstractions
{
    public interface IProductRepository : IRepository<Product, Guid>
    {
        // найти товар по названию
        Task<Product?> FindByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}
