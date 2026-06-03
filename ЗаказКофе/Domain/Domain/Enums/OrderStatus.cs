namespace Domain.Enums
{
    // статус заказа — по нему понятно, что с заказом можно делать
    public enum OrderStatus
    {
        // Новый
        New,

        // Оплачен
        Paid,

        // Готовится
        Preparing,

        // Готов
        Ready,

        // Выдан
        Completed,

        // Отменён
        Cancelled
    }
}
