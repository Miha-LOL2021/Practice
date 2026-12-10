using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    internal class RegularDelivery : Delivery
    {
        private const int IN_CHINA_PRICE = 2;
        private const int IN_CHINA_DELIVERY_TIME_IN_DAYS = 5;
        private const int OUT_CHINA_PRICE = 5;
        private const int OUT_CHINA_DELIVERY_TIME_IN_DAYS = 10;

        public RegularDelivery(Parcel parcel) : base(parcel) { }

        public override double GetPrice()
        {
            if (string.Equals(Parcel.DestinationAddress.Country, "China", StringComparison.OrdinalIgnoreCase))
                return IN_CHINA_PRICE;

            return OUT_CHINA_PRICE;
        }

        public override int GetEstimatedDays()
        {
            if (string.Equals(Parcel.DestinationAddress.Country, "China", StringComparison.OrdinalIgnoreCase))
                return IN_CHINA_DELIVERY_TIME_IN_DAYS;

            return OUT_CHINA_DELIVERY_TIME_IN_DAYS;
        }
    }
}
