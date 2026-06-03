namespace ValueObjects.Base
{
    // базовый класс для всех объектов-значений.
    // хранит одно значение и сравнивается по значению, а не по ссылке.
    // саму проверку значения выполняет наследник в своём конструкторе
    public abstract class ValueObject<T> : IEquatable<ValueObject<T>>
    {
        public T Value { get; }

        protected ValueObject(T value)
        {
            this.Value = value;
        }

        public override string ToString()
        {
            return this.Value!.ToString() ?? this.GetType().ToString();
        }

        public override int GetHashCode()
        {
            return this.Value!.GetHashCode();
        }

        public override bool Equals(object? other)
        {
            return this.Equals(other as ValueObject<T>);
        }

        public bool Equals(ValueObject<T>? other)
        {
            if (other == null)
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            if (this.GetType() != other.GetType())
            {
                return false;
            }
            return other.Value!.Equals(this.Value);
        }

        public static bool operator ==(ValueObject<T>? left, ValueObject<T>? right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(ValueObject<T>? left, ValueObject<T>? right)
        {
            return !(left == right);
        }
    }
}
