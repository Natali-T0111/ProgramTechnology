namespace Domain.Exceptions
{
    // позицию пытались удалить из чужого заказа
    public class OrderItemNotBelongOrderException : InvalidOperationException
    {
        // какая позиция
        public Guid ItemId { get; }

        // из какого заказа её пытались убрать
        public Guid OrderId { get; }

        public OrderItemNotBelongOrderException(Guid itemId, Guid orderId)
            : base("Позиция " + itemId + " не принадлежит заказу " + orderId + ".")
        {
            this.ItemId = itemId;
            this.OrderId = orderId;
        }
    }
}
