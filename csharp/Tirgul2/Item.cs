using Microsoft.AspNetCore.Http.Features;

namespace Name
{
    class Item
    {
        string name;
        string type;
        int expiration;

        public Item(string name, string type, int expiration)
        {
            this.name = name;
            this.type = type;
            this.expiration = expiration;

        }

        public override string ToString()
        {
            return $"Name: {name}. Type: {type}";
        }

        public override bool Equals(object? obj)
        {
            if(obj is Item)
            {
                Item other = (Item) obj;
                return this.name == other.name && this.name == other.name;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(name, type);
        }
    }
}