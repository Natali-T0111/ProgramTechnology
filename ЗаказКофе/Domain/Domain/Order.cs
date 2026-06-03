using ValueObjects;
using Domain.Base;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain
{
    // заказ — корень агрегата. владеет своими позициями и двигается по статусам
    public class Order : Entity<Guid>
    {
        // позиции заказа. наружу отдаём только для чтения
        private readonly List<OrderItem> _items = new List<OrderItem>();

        // номер заказа
        public OrderNumber Number { get; } = default!;

        // имя клиента
        public CustomerName Customer { get; } = default!;

        // текущий статус заказа
        public OrderStatus Status { get; private set; }

        // когда заказ создан
        public DateTime CreatedAt { get; }

        // позиции заказа только для чтения — менять список можно лишь через методы
        public IReadOnlyCollection<OrderItem> Items => this._items.AsReadOnly();

        public Order(OrderNumber number, CustomerName customer)
            : base(Guid.NewGuid())
        {
            // без номера заказа нельзя
            if (number == null)
            {
                throw new NullArgumentException(nameof(number));
            }
            // и без клиента
            if (customer == null)
            {
                throw new NullArgumentException(nameof(customer));
            }

            this.Number = number;
            this.Customer = customer;
            this.Status = OrderStatus.New;
            this.CreatedAt = DateTime.UtcNow;
        }

        // пустой конструктор нужен Entity Framework
        protected Order()
        {
        }

        // добавляем позицию в заказ. менять состав можно только пока заказ новый
        public OrderItem AddItem(Product product, Quantity quantity, CoffeeSize size)
        {
            if (product == null)
            {
                throw new NullArgumentException(nameof(product));
            }
            if (this.Status != OrderStatus.New)
            {
                throw new OrderNotEditableException(this.Id, this.Status);
            }

            OrderItem item = new OrderItem(this, product, quantity, size);
            this._items.Add(item);
            return item;
        }

        // убираем позицию из заказа. тоже только пока заказ новый
        public bool RemoveItem(OrderItem item)
        {
            if (item == null)
            {
                throw new NullArgumentException(nameof(item));
            }
            if (this.Status != OrderStatus.New)
            {
                throw new OrderNotEditableException(this.Id, this.Status);
            }
            if (!this._items.Contains(item))
            {
                throw new OrderItemNotBelongOrderException(item.Id, this.Id);
            }

            this._items.Remove(item);
            return true;
        }

        // оплата заказа: только из New и только если есть что оплачивать
        public void Pay()
        {
            if (this.Status != OrderStatus.New)
            {
                throw new InvalidOrderStatusException(this.Status, "Оплата");
            }
            if (this._items.Count == 0)
            {
                throw new EmptyOrderException(this.Id);
            }

            this.Status = OrderStatus.Paid;
        }

        // бариста берёт заказ в работу: только из Paid
        public void StartPreparing()
        {
            if (this.Status != OrderStatus.Paid)
            {
                throw new InvalidOrderStatusException(this.Status, "Начать приготовление");
            }

            this.Status = OrderStatus.Preparing;
        }

        // заказ готов: только из Preparing
        public void MarkReady()
        {
            if (this.Status != OrderStatus.Preparing)
            {
                throw new InvalidOrderStatusException(this.Status, "Отметить готовым");
            }

            this.Status = OrderStatus.Ready;
        }

        // выдаём заказ клиенту: только из Ready
        public void Complete()
        {
            if (this.Status != OrderStatus.Ready)
            {
                throw new InvalidOrderStatusException(this.Status, "Выдать");
            }

            this.Status = OrderStatus.Completed;
        }

        // отмена заказа: нельзя отменить готовый, выданный или уже отменённый
        public void Cancel()
        {
            if (this.Status == OrderStatus.Ready || this.Status == OrderStatus.Completed || this.Status == OrderStatus.Cancelled)
            {
                throw new InvalidOrderStatusException(this.Status, "Отмена");
            }

            this.Status = OrderStatus.Cancelled;
        }

        // общая сумма заказа — складываем стоимость всех позиций циклом
        public Money CalculateTotal()
        {
            decimal sum = 0;
            foreach (OrderItem item in this._items)
            {
                sum += item.CalculateSubtotal().Value;
            }

            return new Money(sum);
        }
    }
}
