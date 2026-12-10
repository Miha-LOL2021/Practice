using System;
using System.Collections.Generic;
using System.Text;

namespace MovieShop
{
    internal class Client
    {
        public string Name { get; private set; }
        public string LastName { get; private set; }
        public decimal Balance { get; private set; }
        public List<PhysicalMovie> BorrowedList { get; private set; }

        public Client(string name, string secondName)
        {
            Name = name;
            LastName = secondName;
            Balance = 0m;
            BorrowedList = new List<PhysicalMovie>();
        }

        public string AddToBalance(decimal num)
        {
            if (num >= 0)
            {
                if (num < 999999)
                {
                    Balance += num;

                    return $"${num} was add to the balance with owner's name '{Name} {LastName}' successfully";
                }

                return "You can't add to the balance number bigger than $1,000,000";
            }

            return "You can't add to the balance negative number";
        }

        public string SubstractFromBalance(decimal num)
        {
            if (num >= 0)
            {
                Balance -= num;

                return $"${num} was substract to the balance";
            }

            return "You can't add to the balance negative number";
        }

        public override string ToString()
        {
            return $"Name {Name}: Second name {LastName}: Balance {Balance}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Client other)
                return Name == other.Name && LastName == other.LastName;

            return false;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(Name);
            hash.Add(LastName);
            hash.Add(Balance);

            if (BorrowedList != null)
            {
                foreach (var movie in BorrowedList)
                {
                    hash.Add(movie);
                }
            }

            return hash.ToHashCode();
        }
    }
}
