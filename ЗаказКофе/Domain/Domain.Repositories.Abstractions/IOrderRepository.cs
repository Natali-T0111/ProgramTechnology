using Domain;
using Domain.Repositories.Abstractions.Base;

namespace Domain.Repositories.Abstractions
{
    public interface IOrderRepository : IRepository<Order, Guid>
    {
        // найти заказ по его номеру
        Task<Order?> FindByNumberAsync(string orderNumber, CancellationToken cancellationToken = default);
    }
}
