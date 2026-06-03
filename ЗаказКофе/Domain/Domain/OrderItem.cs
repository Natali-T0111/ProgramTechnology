using ValueObjects;
using Domain.Base;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain
{
    // позиция заказа — живёт внутри агрегата Order
    public class OrderItem : Entity<Guid>
    {
        // заказ, которому принадлежит позиция
        public Order Order { get; } = default!;

        // выбранный товар
        public Product Product { get; } = default!;

        // количество
        public Quantity Quantity { get; } = default!;

        // размер напитка
        public CoffeeSize Size { get; }

        public OrderItem(Order order, Product product, Quantity quantity, CoffeeSize size)
            : base(Guid.NewGuid())
        {
            // позиция всегда привязана к заказу
            if (order == null)
            {
                throw new NullArgumentException(nameof(order));
            }
            // и к товару
            if (product == null)
            {
                throw new NullArgumentException(nameof(product));
            }
            // количество тоже обязательно
            if (quantity == null)
            {
                throw new NullArgumentException(nameof(quantity));
            }

            this.Order = order;
            this.Product = product;
            this.Quantity = quantity;
            this.Size = size;
        }

        // пустой конструктор нужен Entity Framework
        protected OrderItem()
        {
        }

        // коэффициент за размер: маленький дешевле, большой дороже
        private decimal SizeMultiplier(CoffeeSize size)
        {
            if (size == CoffeeSize.Small)
            {
                return 1.0m;
            }
            if (size == CoffeeSize.Medium)
            {
                return 1.25m;
            }
            if (size == CoffeeSize.Large)
            {
                return 1.5m;
            }

            // на всякий случай — обычная цена
            return 1.0m;
        }

        // стоимость позиции: цена * коэффициент размера * количество
        public Money CalculateSubtotal()
        {
            return new Money(this.Product.Price.Value * this.SizeMultiplier(this.Size) * this.Quantity.Value);
        }
    }
}
