namespace ValueObjects.Exceptions
{
    // количество порций вышло за допустимый диапазон
    public class QuantityRangeException : ArgumentOutOfRangeException
    {
        public QuantityRangeException(int value, int min, int max)
            : base(nameof(value), value, "Количество должно быть от " + min + " до " + max + ", а получено " + value + ".")
        {
            this.Min = min;
            this.Max = max;
        }

        public int Min { get; }
        public int Max { get; }
    }
}
