using System;
using System.Collections.Generic;

namespace OOP1
{
    internal class StudentSubscriber : Subscriber
    {
        protected override double PenaltyRate { get { return 4.33; } }
        public override int LoanPeriod { get { return 28; } }

        public StudentSubscriber(string name, string familyName, DateTime birthDate) : base(name, familyName, birthDate) { }
    }
}