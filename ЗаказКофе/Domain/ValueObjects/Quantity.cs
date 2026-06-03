using ValueObjects.Base;
using ValueObjects.Exceptions;

namespace ValueObjects
{
    // количество порций в позиции заказа
    public class Quantity : ValueObject<int>
    {
        // в одной позиции от одной до 99 порций
        public const int MIN = 1;
        public const int MAX = 99;

        public Quantity(int value) : base(value)
        {
            if (value < MIN || value > MAX)
            {
                throw new QuantityRangeException(value, MIN, MAX);
            }
        }
    }
}
