using System;

namespace OOP3
{
    internal abstract class Drink : Consumable
    {
        public abstract bool IsAlcohol { get; }

        public override string ToString()
        {
            return base.ToString() + ", Is alcohol:" + IsAlcohol;
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj))
                return false;

            Drink other = (Drink)obj;

            return IsAlcohol == other.IsAlcohol;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + base.GetHashCode();
            hash = hash * 31 + IsAlcohol.GetHashCode();

            return hash;
        }
    }
}
