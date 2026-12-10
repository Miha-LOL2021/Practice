using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    internal class Zone
    {
        private const int MAX_PARCEL_NUMBER = 10_000;
        private Dictionary<string, Parcel> _parcelDictionary;
        public char CharacterOfZone { get; }
        public List<Parcel> ParcelList { get { return new List<Parcel>(_parcelDictionary.Values); } }
        public int ParcelCount { get { return _parcelDictionary.Count; } }

        public Zone(char characterOfZone)
        {
            if (!char.IsLetter(characterOfZone))
                throw new ArgumentException(nameof(characterOfZone) + " must be letter ", nameof(characterOfZone));

            _parcelDictionary = new Dictionary<string, Parcel>();

            CharacterOfZone = characterOfZone;
        }

        public void AddParcel(Parcel parcel)
        {
            ErrorCheck.NullCheck(parcel, nameof(parcel));

            if (_parcelDictionary.Count >= MAX_PARCEL_NUMBER)
                throw new InvalidOperationException("This zone is overcrowded");

            _parcelDictionary.Add(parcel.ID, parcel);
        }

        public double GetTotalCost()
        {
            double parcelTotalCost = 0;

            foreach (Parcel parcel in _parcelDictionary.Values)
            {
                parcelTotalCost += parcel.GetPrice();
            }

            return parcelTotalCost;
        }

        public override string ToString()
        {
            return "Character of zone:" + CharacterOfZone;
        }

        public override bool Equals(object obj)
        {
            Zone other = obj as Zone;

            if (other == null)
                return false;

            return CharacterOfZone == other.CharacterOfZone;
        }

        public override int GetHashCode()
        {
            return CharacterOfZone.GetHashCode();
        }
    }
}
