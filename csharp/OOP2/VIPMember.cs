namespace OOP2
{
    internal class VIPMember : Client
    {
        private const double DISCOUNT = 0.1;
        private const int MIN_DEBT = 0;
        private const int MAX_DEBT = 100_000_000;
        private double _totalDebt = 0;

        public double TotalDebt { get { return _totalDebt; } }

        public VIPMember(string name, string familyName, Address address) : base(name, familyName, address) { }

        public static VIPMember UpgradeToVIPMember(Client client)
        {
            return new VIPMember(client.Name, client.FamilyName, client.Address);
        }

        public override void AddDebt(double debt)
        {
            ErrorCheck.SmallerCheck(debt, MIN_DEBT, nameof(debt));
            ErrorCheck.BiggerCheck(debt, MAX_DEBT, nameof(debt));

            _totalDebt += debt;
        }

        public override double GetDiscount()
        {
            return DISCOUNT;
        }

        public override string ToString()
        {
            return base.ToString() + ", Total debt:" + _totalDebt + ", Discount:" + DISCOUNT;
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj))
                return false;

            return _totalDebt == ((VIPMember)obj)._totalDebt;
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
