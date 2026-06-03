using ValueObjects.Base;
using ValueObjects.Exceptions;

namespace ValueObjects
{
    // цена товара в меню. должна быть положительной
    public class Price : ValueObject<decimal>
    {
        public Price(decimal amount) : base(amount)
        {
            // цена ноль или меньше не имеет смысла
            if (amount <= 0)
            {
                throw new PriceMustBePositiveException(amount);
            }
        }
    }
}
