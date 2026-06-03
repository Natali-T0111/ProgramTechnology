namespace ValueObjects.Exceptions
{
    // денежная сумма не может быть отрицательной
    public class NegativeAmountException : ArgumentOutOfRangeException
    {
        public NegativeAmountException(decimal value)
            : base(nameof(value), value, "Денежная сумма не может быть отрицательной, а получено " + value + ".")
        {
        }
    }
}
