using System;

namespace OOP4
{
    internal abstract class Person
    {
        private const int MAX_AGE_IN_DAYS = 43800;
        private const int MIN_AGE_IN_DAYS = 0;
        public string Name { get; }
        public string FamilyName { get; }
        public DateTime BirthDate { get; }
        public string Id { get; }
        public Profession Profession { get; }
        public string FullName => Name + " " + FamilyName;
        public int Age => (int)(DateTime.Now - BirthDate).TotalDays / 365; 

        public Person(string name, string familyName, DateTime birthDate, Profession profession)
        {
            ErrorCheck.EmptyCheck(name, nameof(name));
            ErrorCheck.EmptyCheck(familyName, nameof(familyName));

            Id id = new Id("0123456789", 8);

            Name = name;
            FamilyName = familyName;
            Id = id.Value;
            BirthDate = ErrorCheck.DateCheck(birthDate, MIN_AGE_IN_DAYS, MAX_AGE_IN_DAYS, nameof(birthDate));
            Profession = profession;
        }

        public override string ToString()
        {
            return $"Name:{FullName}, Birth date:{BirthDate.ToString("d")}, Age:{Age}, Id:{Id}, Profession:{Profession}";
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
