using System;

namespace OOP2
{
    internal class Client
    {
        private const string ID_CHARACTERS = "0123456789";

        public string Name { get; }
        public string FamilyName { get; }
        public string ID { get; }
        public Address Address { get; }

        public string FullName { get { return Name + " " + FamilyName; } }

        public Client(string name, string familyName, Address address)
        {
            ID id = new ID(8, ID_CHARACTERS);

            Name = ErrorCheck.EmptyCheck(name, nameof(name));
            FamilyName = ErrorCheck.EmptyCheck(familyName, nameof(familyName));
            Address = ErrorCheck.NullCheck(address, nameof(address));
            ID = id.Value;
        }

        public virtual void AddDebt(double debt) { }
        public virtual double GetDiscount() { return 0; }

        public override string ToString()
        {
            return "Name:" + Name + ", Family name:" + FamilyName + ", Address:(" + Address + ")";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Client other = (Client)obj;

            return Name == other.Name && FamilyName == other.FamilyName
                && ID == other.ID && Address.Equals(other.Address);
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Name.GetHashCode();
            hash = hash * 31 + FamilyName.GetHashCode();
            hash = hash * 31 + ID.GetHashCode();
            hash = hash * 31 + Address.GetHashCode();
            return hash;
        }
    }
}
