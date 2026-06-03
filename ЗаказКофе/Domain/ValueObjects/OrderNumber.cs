using ValueObjects.Base;
using ValueObjects.Exceptions;

namespace ValueObjects
{
    // номер заказа
    public class OrderNumber : ValueObject<string>
    {
        public const int MIN = 4;
        public const int MAX = 20;

        public OrderNumber(string number) : base(number)
        {
            // номер обязателен
            if (string.IsNullOrWhiteSpace(number))
            {
                throw new EmptyTextException(nameof(number));
            }
            // и должен укладываться в разумную длину
            if (number.Length < MIN || number.Length > MAX)
            {
                throw new TextLengthException(nameof(number), MIN, MAX);
            }
        }
    }
}
