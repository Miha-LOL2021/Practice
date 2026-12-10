namespace OOP2
{
    internal class BoxSize
    {
        private const int MIN_VALUE = 0;
        private const int MAX_VALUE = 10_000;
        public double Value { get; }

        private BoxSize(double value)
        {
            Value = value;
        }

        public static readonly BoxSize Small = new BoxSize(10);
        public static readonly BoxSize Medium = new BoxSize(25);
        public static readonly BoxSize Large = new BoxSize(100);

        public static BoxSize Custom(double value)
        {
            ErrorCheck.SmallerCheck(value, MIN_VALUE, nameof(value));
            ErrorCheck.BiggerCheck(value, MAX_VALUE, nameof(value));

            return new BoxSize(value);
        }

        public override string ToString()
        {
            return "Value:" + Value;
        }

        public override bool Equals(object obj)
        {
            BoxSize other = obj as BoxSize;

            if (other == null)
                return false;

            return Value == other.Value;
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
    }
}