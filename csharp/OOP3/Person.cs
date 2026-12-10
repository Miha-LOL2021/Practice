using System;

namespace OOP3
{
    internal abstract class Person
    {
        private const int MIN_AGE = 0;
        private const int MAX_AGE_IN_DAYS = 43_200;

        public string Name { get; }
        public string FamilyName { get; }
        public string FullName => Name + " " + FamilyName;
        public string Id { get; }
        public DateTime BirthDate { get;}

        protected Person(string name, string familyName, DateTime birthDate)
        {
            ErrorCheck.EmptyCheck(name, nameof(name));
            ErrorCheck.EmptyCheck(familyName, nameof(familyName));

            if (birthDate > DateTime.Now)
                throw new ArgumentOutOfRangeException(nameof(birthDate), "Birth date cannot be in the future");

            TimeSpan diff = DateTime.Now - birthDate;

            ErrorCheck.SmallerCheck(diff.TotalDays, MIN_AGE, nameof(birthDate));
            ErrorCheck.BiggerCheck(diff.TotalDays, MAX_AGE_IN_DAYS, nameof(birthDate));

            Id id = new Id();

            Name = name;
            FamilyName = familyName;
            BirthDate = birthDate;
            Id = id.Value;
        }

        public override string ToString()
        {
            return "Name:" + Name + ", Family name:" + FamilyName + ", Id:" + Id + ", Birth date:" + BirthDate.ToString("d");
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Person other = (Person)obj;

            return Id == other.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
