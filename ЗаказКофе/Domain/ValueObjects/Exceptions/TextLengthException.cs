namespace ValueObjects.Exceptions
{
    // длина строки вышла за допустимый диапазон
    public class TextLengthException : ArgumentException
    {
        public TextLengthException(string paramName, int min, int max)
            : base("Длина поля \"" + paramName + "\" должна быть от " + min + " до " + max + " символов.")
        {
            this.Min = min;
            this.Max = max;
        }

        public int Min { get; }
        public int Max { get; }
    }
}
