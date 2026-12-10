using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace OOP2
{
    internal class Address
    {
        private const int MAX_HOUSE_NUMBER = 250;
        private const int MAX_FLOOR = 100;
        private const int MAX_APARTMENT = 10_000;
        private const int MIN_VALUE = 1;

        private readonly int _floor;
        private readonly int _apartment;

        public string Country { get; }
        public string City { get; }
        public int HouseNumber { get; }
        public bool IsPrivateHouse { get; }
        public int Floor { get { if (IsPrivateHouse) throw new InvalidOperationException("Private house don't have a floor address"); return _floor; } }
        public int Apartment { get { if (IsPrivateHouse) throw new InvalidOperationException("Private house don't have a apartment address"); return _apartment; } }

        public Address(string country, string city, int houseNumber)
        {
            Country = ErrorCheck.EmptyCheck(country, nameof(country));
            City = ErrorCheck.EmptyCheck(city, nameof(city));

            ErrorCheck.SmallerCheck(houseNumber, MIN_VALUE, nameof(houseNumber));
            ErrorCheck.BiggerCheck(houseNumber, MAX_HOUSE_NUMBER, nameof(houseNumber));

            HouseNumber = houseNumber;
            IsPrivateHouse = true;
        }
        public Address(string country, string city, int houseNumber, int floor, int apartment)
        {
            Country = ErrorCheck.EmptyCheck(country, nameof(country));
            City = ErrorCheck.EmptyCheck(city, nameof(city));

            ErrorCheck.SmallerCheck(houseNumber, MIN_VALUE, nameof(houseNumber));
            ErrorCheck.BiggerCheck(houseNumber, MAX_HOUSE_NUMBER, nameof(houseNumber));
            ErrorCheck.SmallerCheck(floor, MIN_VALUE, nameof(floor));
            ErrorCheck.BiggerCheck(floor, MAX_FLOOR, nameof(floor)); 
            ErrorCheck.SmallerCheck(apartment, MIN_VALUE, nameof(apartment));
            ErrorCheck.BiggerCheck(apartment, MAX_APARTMENT, nameof(apartment));

            HouseNumber = houseNumber;
            IsPrivateHouse = false;
            _floor = floor;
            _apartment = apartment;
        }

        public override string ToString()
        {
            if (!IsPrivateHouse)
            {
                return "Country:" + Country + ", City:" + City + ", House number:" + HouseNumber + ", Is private house:" + IsPrivateHouse + ", Floor:" + Floor + ", Apartment:" + Apartment;
            }

            return "Country:" + Country + ", City:" + City + ", House number:" + HouseNumber + ", Is private house:" + IsPrivateHouse;
        }

        public override bool Equals(object obj)
        {
            Address other = obj as Address;

            if (other == null)
                return false;

            if (!IsPrivateHouse)
            {
                return Country == other.Country && City == other.City && HouseNumber == other.HouseNumber && IsPrivateHouse == other.IsPrivateHouse && Floor == other.Floor && Apartment == other.Apartment;
            }

            return Country == other.Country && City == other.City && HouseNumber == other.HouseNumber && IsPrivateHouse == other.IsPrivateHouse;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Country.GetHashCode();
            hash = hash * 31 + City.GetHashCode();
            hash = hash * 31 + HouseNumber;
            hash = hash * 31 + IsPrivateHouse.GetHashCode();

            if (!IsPrivateHouse)
            {
                hash = hash * 31 + Floor;
                hash = hash * 31 + Apartment;
            }
            
            return hash;
        }
    }
}