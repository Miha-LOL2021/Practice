using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4
{
    internal class Cat : Animal
    {
        public bool IsIndoor { get; set; }
        public Cat(int numberOfLegs, int lifespane, bool isMammal, bool IsIndoor)
            : base(numberOfLegs, lifespane, isMammal)
        {
            this.IsIndoor = IsIndoor;
        }

        public override string MakeSound()
        {
            return "Meow-meow";
        }

        public override bool Equals(object obj)
        {
            if (obj is Cat)
            {
                Cat other = (Cat)obj;
                return this.NumberOfLegs == other.NumberOfLegs && this.IsMammal == other.IsMammal && this.Lifespan == other.Lifespan && this.IsIndoor == other.IsIndoor;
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
                hash = hash * 23 + IsIndoor.GetHashCode();
                return hash;
            }
        }
    }
}
