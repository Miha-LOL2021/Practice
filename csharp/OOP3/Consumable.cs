namespace OOP3
{
    internal abstract class Consumable
    {
        public abstract string Name { get; }
        public abstract decimal Price { get; }

        public override string ToString()
        {
            return "Name:" + Name + ", Price:" + Price;
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Consumable other = (Consumable)obj;

            return Name == other.Name && Price == other.Price;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Name.GetHashCode();
            hash = hash * 31 + Price.GetHashCode();

            return hash;
        }
    }
}
