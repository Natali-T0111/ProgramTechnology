using ValueObjects;
using Domain.Base;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain
{
    // товар из меню — отдельный агрегат. цену и название можно менять
    public class Product : Entity<Guid>
    {
        // название товара
        public ProductName Name { get; private set; } = default!;

        // цена товара
        public Price Price { get; private set; } = default!;

        // категория товара
        public ProductCategory Category { get; }

        public Product(ProductName name, Price price, ProductCategory category)
            : base(Guid.NewGuid())
        {
            // без названия товара быть не может
            if (name == null)
            {
                throw new NullArgumentException(nameof(name));
            }
            // без цены тоже
            if (price == null)
            {
                throw new NullArgumentException(nameof(price));
            }

            this.Name = name;
            this.Price = price;
            this.Category = category;
        }

        // пустой конструктор нужен Entity Framework
        protected Product()
        {
        }

        // меняем цену товара. если новая цена такая же — ничего не делаем
        public bool ChangePrice(Price newPrice)
        {
            if (newPrice == null)
            {
                throw new NullArgumentException(nameof(newPrice));
            }
            if (this.Price == newPrice)
            {
                return false;
            }

            this.Price = newPrice;
            return true;
        }

        // переименовываем товар. если имя то же самое — ничего не делаем
        public bool Rename(ProductName newName)
        {
            if (newName == null)
            {
                throw new NullArgumentException(nameof(newName));
            }
            if (this.Name == newName)
            {
                return false;
            }

            this.Name = newName;
            return true;
        }
    }
}
