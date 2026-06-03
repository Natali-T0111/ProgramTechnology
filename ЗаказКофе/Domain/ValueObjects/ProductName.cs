using ValueObjects.Base;
using ValueObjects.Exceptions;

namespace ValueObjects
{
    // название товара меню
    public class ProductName : ValueObject<string>
    {
        public const int MIN = 2;
        public const int MAX = 100;

        public ProductName(string name) : base(name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new EmptyTextException(nameof(name));
            }
            if (name.Length < MIN || name.Length > MAX)
            {
                throw new TextLengthException(nameof(name), MIN, MAX);
            }
        }
    }
}
