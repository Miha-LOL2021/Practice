using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    internal class DeliveryCenter
    {
        private const string ZONES = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private Dictionary<char, Zone> _zoneDictionary;

        public string Name { get; }
        public List<Zone> ZoneList { get { return new List<Zone>(_zoneDictionary.Values); } }

        public DeliveryCenter(string name)
        {
            _zoneDictionary = new Dictionary<char, Zone>();

            foreach (char c in ZONES)
            {
                _zoneDictionary.Add(c, new Zone(c));
            }

            ErrorCheck.EmptyCheck(name, nameof(name));

            Name = name;
        }

        public void AddParcel(Parcel parcel)
        {
            ErrorCheck.NullCheck(parcel, nameof(parcel));

            Zone zone = _zoneDictionary[parcel.Zone];

            zone.AddParcel(parcel);
        }

        public string GetInfo()
        {
            StringBuilder info = new StringBuilder();

            foreach (Zone zone in ZoneList)
            {
                if (zone.ParcelCount != 0)
                    info.Append($"Zone {zone.CharacterOfZone}:\n" + "Count of parcel:" + zone.ParcelCount + ", Total parcel cost:$" + zone.GetTotalCost() + "\n");
            }

            return info.ToString();
        }

        public override string ToString()
        {
            return "Name:" + Name;
        }

        public override bool Equals(object obj)
        {
            DeliveryCenter other = obj as DeliveryCenter;

            if (other == null)
                return false;

            return Name == other.Name;
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }
    }
}
