using ValueObjects.Base;
using ValueObjects.Exceptions;

namespace ValueObjects
{
    // имя клиента
    public class CustomerName : ValueObject<string>
    {
        public const int MIN = 2;
        public const int MAX = 100;

        public CustomerName(string name) : base(name)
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
