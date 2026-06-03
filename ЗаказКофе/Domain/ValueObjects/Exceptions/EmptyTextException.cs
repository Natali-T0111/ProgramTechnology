namespace ValueObjects.Exceptions
{
    // строковое значение пустое или состоит из одних пробелов
    public class EmptyTextException : ArgumentException
    {
        public EmptyTextException(string paramName)
            : base("Поле \"" + paramName + "\" не должно быть пустым.")
        {
        }
    }
}
