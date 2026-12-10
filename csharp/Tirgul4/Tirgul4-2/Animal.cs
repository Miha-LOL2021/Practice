using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4
{
    internal class Animal
    {
        public int NumberOfLegs { get; set; }
        public int Lifespan { get; set; }
        public bool IsMammal { get; set; }

        public Animal(int numberOfLegs, int lifespane, bool isMammal)
        {
            this.NumberOfLegs = numberOfLegs;
            this.Lifespan = lifespane;
            this.IsMammal = isMammal;
        }

        public virtual string MakeSound()
        {
            return "Animal sound";
        }

        public override bool Equals(object obj)
        {
            if (obj is Animal)
            {
                Animal other = (Animal)obj;
                return this.NumberOfLegs == other.NumberOfLegs && this.IsMammal == this.IsMammal && this.Lifespan == this.Lifespan;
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
                return hash;
            }
        }

        public override string ToString()
        {
            return $"Number of legs {NumberOfLegs}. Lifespane {Lifespan}. Is Mammal {IsMammal}";
        }
    }
}

