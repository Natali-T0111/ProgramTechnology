namespace Domain.Exceptions
{
    // пустой заказ оплатить нельзя — в нём нет ни одной позиции
    public class EmptyOrderException : InvalidOperationException
    {
        // какой заказ оказался пустым
        public Guid OrderId { get; }

        public EmptyOrderException(Guid orderId)
            : base("Нельзя оплатить пустой заказ " + orderId + " — в нём нет позиций.")
        {
            this.OrderId = orderId;
        }
    }
}
