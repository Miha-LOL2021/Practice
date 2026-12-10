using System;
using System.Collections.Generic;

namespace OOP1
{
    internal class BasicSubscriber : Subscriber
    {
        protected override double PenaltyRate { get { return 7.54; } }
        public override int LoanPeriod { get { return 14; } } 

        public BasicSubscriber(string name, string familyName, DateTime birthDate) : base(name, familyName, birthDate) { }
    }
}