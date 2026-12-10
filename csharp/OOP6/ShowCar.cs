using System;
using System.Collections.Generic;

namespace OOP6
{
    internal sealed class ShowCar : Car
    {
        protected override string CarTypeLabel => "Show Car";
        public DateTime DateOfArrival { get; }
        public int Kilometers { get; }


        public ShowCar(List<string> equipments, Color color, string makerCompany, string model, DateTime makeDate, TypeOfEngine typeOfEngine, 
            int horsePower, DateTime dateOfArrival, int kilometers) : base(equipments, color, makerCompany, model, makeDate, typeOfEngine, horsePower)
        {
            DateOfArrival = ErrorCheck.DateCheck(dateOfArrival, nameof(dateOfArrival));
            Kilometers = ErrorCheck.NegativeCheck(kilometers, nameof(kilometers));
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj))
                return false;

            ShowCar other = (ShowCar)obj;

            return DateOfArrival == other.DateOfArrival && Kilometers == other.Kilometers;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), DateOfArrival, Kilometers);
        }
    }
}
