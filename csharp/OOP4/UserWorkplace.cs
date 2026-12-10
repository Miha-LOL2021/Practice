using System;

namespace OOP4
{
    internal sealed class UserWorkplace
    {
        private const int MAX_TIME_IN_WORKPLACE_IN_DAYS = 43800;
        private const int MIN_TIME_IN_WORKPLACE_IN_DAYS = 0;

        public string Name { get; }
        public DateTime StartDate { get; }
        public DateTime EndDate { get; }

        public UserWorkplace(string name, DateTime startDate, DateTime endDate)
        {
            Name = ErrorCheck.EmptyCheck(name, nameof(name));
            StartDate = ErrorCheck.DateCheck(startDate, MIN_TIME_IN_WORKPLACE_IN_DAYS, MAX_TIME_IN_WORKPLACE_IN_DAYS, nameof(startDate));
            if (endDate != default)
                EndDate = ErrorCheck.DateCheck(endDate, MIN_TIME_IN_WORKPLACE_IN_DAYS, MAX_TIME_IN_WORKPLACE_IN_DAYS, nameof(endDate));
        }

        public override string ToString()
        {
            if (EndDate != default)
                return $"Name:{Name}, Start date:{StartDate.ToString("Y")}, End date {EndDate.ToString("Y")}";

            return $"Name:{Name}, Start date:{StartDate.ToString("Y")}";
        }

        public override bool Equals(object obj)
        {
            UserWorkplace other = obj as UserWorkplace;

            if (other == null)
                return false;

            return Name == other.Name && StartDate == other.StartDate && EndDate == other.EndDate;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Name.GetHashCode();
            hash = hash * 31 + StartDate.GetHashCode();
            hash = hash * 31 + EndDate.GetHashCode();
            return hash;
        }
    }
}