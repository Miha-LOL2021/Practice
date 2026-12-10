using System;

namespace OOP1
{
    internal abstract class Person
    {
        protected readonly string _name;
        protected readonly string _familyName;
        protected readonly DateTime _birthDate;
        private const int MAX_AGE = 120; 
        private const int MIN_AGE = 3;

        public string Name { get { return _name; } }
        public string FamilyName { get { return _familyName; } }
        public string FullName { get { return _name + " " + _familyName; } }
        public DateTime BirthDate { get { return _birthDate; } }

        public Person(string name, string familyName, DateTime birthDate)
        {
            _name = NullOrEmptyCheck(name, nameof(name), "Name cannot be empty");
            _familyName = NullOrEmptyCheck(familyName, nameof(familyName), "Family Name cannot be empty");

            if (DateTime.Now.Year - birthDate.Year >= MAX_AGE)
                throw new ArgumentOutOfRangeException(nameof(birthDate), "The age is too old to borrow books");

            if (DateTime.Now.Year - birthDate.Year <= MIN_AGE)
                throw new ArgumentOutOfRangeException(nameof(birthDate), "The age is too young to borrow books");

            _birthDate = birthDate;
        }

        private static string NullOrEmptyCheck(string value, string parameterName, string message)
        {
            if (value == null)
                throw new ArgumentNullException(parameterName);

            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(message, parameterName);

            return value;
        }

        public override string ToString()
        {
            return "(Name:" + _name + ", Family name:" + _familyName + ", Birth date:" + _birthDate + ")";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Person other = obj as Person;

            return _name == other._name && _familyName == other._familyName && _birthDate == other._birthDate;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + _name.GetHashCode();
            hash = hash * 31 + _familyName.GetHashCode();
            hash = hash * 31 + _birthDate.GetHashCode();
            return hash;
        }
    }
}