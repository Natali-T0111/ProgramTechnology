using Domain.Base;

namespace Domain.Repositories.Abstractions.Base
{
    // общий контракт репозитория для сущностей доменного слоя.
    // конкретная реализация (Entity Framework) появится в слое инфраструктуры
    public interface IRepository<TEntity, TId>
        where TEntity : Entity<TId>
        where TId : struct, IEquatable<TId>
    {
        // получить все записи
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

        // найти запись по идентификатору; вернуть null, если её нет
        Task<TEntity?> FindByIdAsync(TId id, CancellationToken cancellationToken = default);

        // добавить новую запись
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

        // обновить существующую запись
        void Update(TEntity entity);

        // удалить запись
        void Remove(TEntity entity);
    }
}
