using System;
using System.Collections.Generic;

namespace OOP1
{
    internal class DisabledSubscriber : Subscriber
    {
        protected override double PenaltyRate 
        {
            get 
            {
                if (IsHeHasAnIntellectualDisability)
                    return 0;

                return 4.33; 
            } 
        }
        public override int LoanPeriod 
        { 
            get 
            {
                if (IsHeHasAnIntellectualDisability)
                    return 42;

                return 44; 
            } 
        }
        public bool IsHeHasAnIntellectualDisability { get; set; }

        public DisabledSubscriber(string name, string familyName, DateTime birthDate, bool isHeHasAnIntellectualDisability) : base(name, familyName, birthDate)
        {
            IsHeHasAnIntellectualDisability = isHeHasAnIntellectualDisability;
        }
    }
}