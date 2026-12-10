using System;
using System.Collections.Generic;

namespace OOP3
{
    internal class Id
    {
        private const int MAX_COMBINATION = 100_000_000;
        private const int ID_LENGTH = 8;

        private static Random _random = new Random();
        private static HashSet<string> _hashSet = new HashSet<string>();

        public string Value { get; }

        public Id()
        {
            for (int i = 10; i > 0; i--)
            {
                string randomId = _random.Next(100_000_000).ToString("D" + ID_LENGTH);

                if (_hashSet.Add(randomId))
                {
                    Value = randomId;

                    break;
                }
            }

            if (Value == null)
                throw new ArgumentException("All id is already taken", "Id");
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