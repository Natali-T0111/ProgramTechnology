using ValueObjects.Base;
using ValueObjects.Exceptions;

namespace ValueObjects
{
    // денежная сумма (подытог позиции или итог заказа). не может быть отрицательной
    public class Money : ValueObject<decimal>
    {
        public Money(decimal amount) : base(amount)
        {
            // ноль допустим, минус — нет
            if (amount < 0)
            {
                throw new NegativeAmountException(amount);
            }
        }
    }
}
