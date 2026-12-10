using System;

namespace OOP5
{
    internal abstract class Person
    {
        private const int MAX_AGE = 120;

        public string Name { get; }
        public string FamilyName { get; }
        public DateTime BirthDate { get; }
        public string FullName => Name + " " + FamilyName;
        public int Age => (int)((DateTime.Now - BirthDate).TotalDays / 365);

        public Person(string name, string familyName, DateTime birthDate)
        {
            Name = ErrorCheck.EmptyCheck(name, nameof(name));
            FamilyName = ErrorCheck.NullCheck(familyName, nameof(familyName));
            BirthDate = ErrorCheck.DateCheck(birthDate, MAX_AGE, nameof(birthDate));
        }

        public override string ToString()
        {
            return $"Name:{FullName}, Age:{Age}, Birth date:{BirthDate.ToShortDateString()}";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Person other = (Person)obj;

            return FullName == other.FullName && BirthDate == other.BirthDate;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + FullName.GetHashCode();
            hash = hash * 31 + BirthDate.GetHashCode();
            return hash;
        }
    }
}
