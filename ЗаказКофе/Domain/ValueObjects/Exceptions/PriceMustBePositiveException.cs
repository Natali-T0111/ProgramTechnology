namespace ValueObjects.Exceptions
{
    // цена товара должна быть строго больше нуля
    public class PriceMustBePositiveException : ArgumentOutOfRangeException
    {
        public PriceMustBePositiveException(decimal value)
            : base(nameof(value), value, "Цена должна быть больше нуля, а получено " + value + ".")
        {
        }
    }
}
