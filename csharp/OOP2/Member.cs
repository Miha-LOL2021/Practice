using System;

namespace OOP2
{
    internal class Member : Client
    {
        private const int MIN_DEBT = 0;
        private const int MAX_DEBT = 100_000_000;
        private double _totalDebt = 0;

        public double TotalDebt { get { return _totalDebt; } }

        public Member(string name, string familyName, Address address) : base(name, familyName, address) { }

        public static Member UpgradeToMember(Client client)
        {
            return new Member(client.Name, client.FamilyName, client.Address);
        }

        public override void AddDebt(double debt)
        {
            ErrorCheck.SmallerCheck(debt, MIN_DEBT, nameof(debt));
            ErrorCheck.BiggerCheck(debt, MAX_DEBT, nameof(debt));

            _totalDebt += debt;
        }

        public override double GetDiscount()
        {
            if (_totalDebt > 20000)
                return 0.08;
            if (_totalDebt > 5000)
                return 0.05;
            if (_totalDebt > 1000)
                return 0.025;

            return 0;
        }

        public override string ToString()
        {
            return base.ToString() + ", Total debt:" + _totalDebt;
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj))
                return false;

            return _totalDebt == ((Member)obj)._totalDebt;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + base.GetHashCode();
            hash = hash * 31 + TotalDebt.GetHashCode();
            return hash;
        }
    }
}