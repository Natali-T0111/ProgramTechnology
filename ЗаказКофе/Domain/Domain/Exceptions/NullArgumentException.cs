namespace Domain.Exceptions
{
    // обязательный аргумент оказался null, хотя так быть не должно
    public class NullArgumentException : ArgumentNullException
    {
        public NullArgumentException(string paramName)
            : base(paramName, "Обязательный аргумент \"" + paramName + "\" не задан (null).")
        {
        }
    }
}
