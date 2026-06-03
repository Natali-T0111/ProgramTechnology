using Domain.Enums;

namespace Domain.Exceptions
{
    // действие над заказом недопустимо в его текущем статусе
    public class InvalidOrderStatusException : InvalidOperationException
    {
        // текущий статус заказа
        public OrderStatus Current { get; }

        // какое действие пытались выполнить
        public string Action { get; }

        public InvalidOrderStatusException(OrderStatus current, string action)
            : base("Действие \"" + action + "\" недопустимо для заказа в статусе " + current + ".")
        {
            this.Current = current;
            this.Action = action;
        }
    }
}
