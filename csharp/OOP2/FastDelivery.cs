using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    internal class FastDelivery : RegularDelivery
    {
        private const int DELIVERY_TIME_IN_DAYS = 1;

        public FastDelivery(Parcel parcel) : base(parcel) { }

        public override double GetPrice()
        {
            return Parcel.GetPrice() * 0.1;
        }

        public override int GetEstimatedDays()
        {
            return DELIVERY_TIME_IN_DAYS;
        }
    }
}
