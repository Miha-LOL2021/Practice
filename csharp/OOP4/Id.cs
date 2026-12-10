using System;
using System.Text;

namespace OOP4
{
    internal sealed class Id
    {
        private const int MAX_ID_LENGTH = 16;
        private const int MIN_ID_LENGTH = 1;

        private static Random _random = new Random();

        public string Value { get; }

        public Id(string characters, int length)
        {
            ErrorCheck.EmptyCheck(characters, nameof(characters));
            ErrorCheck.SmallerCheck(length, MIN_ID_LENGTH, nameof(length));
            ErrorCheck.BiggerCheck(length, MAX_ID_LENGTH, nameof(length));
            
            StringBuilder id = new StringBuilder();

            for (int j = length; j > 0; j--)
            {
                id.Append(characters[_random.Next(characters.Length)]);
            }

            Value = id.ToString();
        }

        public override string ToString()
        {
            return "Value:" + Value;
        }

        public override bool Equals(object obj)
        {
            Id other = obj as Id;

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
