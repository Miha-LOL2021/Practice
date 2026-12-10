using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP2
{
    internal abstract class Delivery
    {
        public Parcel Parcel { get; }
        public DateTime DispatchDate { get; protected set; }
        public Status Status { get; protected set; }

        protected Delivery(Parcel parcel)
        {
            ErrorCheck.NullCheck(parcel, nameof(parcel));

            Parcel = parcel;
            Status = Status.Waiting;
        }

        public abstract double GetPrice();

        public abstract int GetEstimatedDays();

        public void Send()
        {
            DispatchDate = DateTime.Now;
        }

        public void UpdateStatus(Status status)
        {
            Status = status;
        }

        public override string ToString()
        {
            return "Parcel:(" + Parcel + "), Dispatch Date:" + DispatchDate + ", Status:" + Status;
        }

        public override bool Equals(object obj)
        {
            Delivery other = obj as Delivery;

            if (other == null)
                return false;

            return Parcel.Equals(other.Parcel);
        }

        public override int GetHashCode()
        {
            return Parcel.GetHashCode();
        }
    }
}
