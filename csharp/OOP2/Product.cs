using System;

namespace OOP2
{
    internal class Product
    {
        private const int MAX_VOLUME = 10_000;
        private const int MIN_VOLUME = 1;
        private const int MAX_PRICE = 100_000_000;
        private const int MIN_PRICE = 0;

        public string Name { get; }
        public double Volume { get; }
        public string ManufacturingCompany { get; }
        public double Price { get; }

        public Product(string name, string manufacturingCompany, double volume, double price)
        {
            Name = ErrorCheck.EmptyCheck(name, nameof(name));
            ManufacturingCompany = ErrorCheck.EmptyCheck(manufacturingCompany, nameof(manufacturingCompany));

            ErrorCheck.SmallerCheck(volume, MIN_VOLUME, nameof(volume));
            ErrorCheck.BiggerCheck(volume, MAX_VOLUME, nameof(volume));
            ErrorCheck.SmallerCheck(price, MIN_PRICE, nameof(price));
            ErrorCheck.BiggerCheck(price, MAX_PRICE, nameof(price));

            Volume = volume;
            Price = price;
        }

        public override string ToString()
        {
            return "Name:" + Name + ", Volume:" + Volume;
        }

        public override bool Equals(object obj)
        {
            Product other = obj as Product;

            if (other == null)
                return false;

            return Name == other.Name && Volume == other.Volume;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Name.GetHashCode();
            hash = hash * 31 + Volume.GetHashCode();
            return hash;
        }
    }
}
