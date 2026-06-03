namespace Domain.Base
{
    // базовый класс сущности. у каждой сущности есть идентификатор,
    // по нему сущности и различаются (а не по содержимому полей)
    public abstract class Entity<TId> where TId : struct, IEquatable<TId>
    {
        // идентификатор сущности
        public TId Id { get; }

        protected Entity(TId id)
        {
            this.Id = id;
        }

        // пустой конструктор нужен Entity Framework, чтобы создавать объекты из базы
        protected Entity()
        {
        }
    }
}
