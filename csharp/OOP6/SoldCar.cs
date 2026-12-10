using System;
using System.Collections.Generic;

namespace OOP6
{
    internal sealed class SoldCar : Car
    {
        protected override string CarTypeLabel => "Sold Car";
        public string ClientName { get; }
        public decimal Price { get; }
        public string AgentName { get; }

        public SoldCar(List<string> equipments, Color color, string makerCompany, string model, DateTime makeDate, TypeOfEngine typeOfEngine, 
            int horsePower, string clientName, decimal price, string agentName) : base(equipments, color, makerCompany, model, makeDate, typeOfEngine, horsePower)
        {
            ClientName = ErrorCheck.EmptyCheck(clientName, nameof(clientName));
            Price = ErrorCheck.NegativeCheck(price, nameof(price));
            AgentName = ErrorCheck.EmptyCheck(agentName, nameof(agentName));
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj))
                return false;

            SoldCar other = (SoldCar)obj;

            return ClientName == other.ClientName && Price == other.Price && AgentName == other.AgentName;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), ClientName, Price, AgentName);
        }
    }
}
