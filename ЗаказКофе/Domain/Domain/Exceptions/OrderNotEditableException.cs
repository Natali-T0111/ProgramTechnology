using Domain.Enums;

namespace Domain.Exceptions
{
    // заказ нельзя менять — он уже не в статусе New
    public class OrderNotEditableException : InvalidOperationException
    {
        // какой заказ пытались изменить
        public Guid OrderId { get; }

        // в каком статусе он был
        public OrderStatus Status { get; }

        public OrderNotEditableException(Guid orderId, OrderStatus status)
            : base("Заказ " + orderId + " нельзя изменять в статусе " + status + ".")
        {
            this.OrderId = orderId;
            this.Status = status;
        }
    }
}
