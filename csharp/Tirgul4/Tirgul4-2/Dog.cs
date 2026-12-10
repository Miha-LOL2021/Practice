using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4
{
    internal class Dog : Animal
    {
        public string Breed { get; set; }
        public Dog(int numberOfLegs, int lifespane, bool isMammal, string Breed)
            : base(numberOfLegs, lifespane, isMammal)
        {
            this.Breed = Breed;
        }

        public override string MakeSound()
        {
            return "Woof-woof";
        }

        public override bool Equals(object obj)
        {
            if (obj is Dog)
            {
                Dog other = (Dog)obj;
                return this.NumberOfLegs == other.NumberOfLegs && this.IsMammal == other.IsMammal && this.Lifespan == other.Lifespan && this.Breed == other.Breed;
            }
            return false;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + NumberOfLegs.GetHashCode();
                hash = hash * 23 + Lifespan.GetHashCode();
                hash = hash * 23 + IsMammal.GetHashCode();
                hash = hash * 23 + Breed.GetHashCode();
                return hash;
            }
        }
    }
}
