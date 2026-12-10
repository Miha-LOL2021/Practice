using System;

namespace OOP5
{
    internal sealed class RegularUser : User
    {
        protected override int HowManySongsCanUserAddToFavorite => 10;
        public RegularUser(string name, string familyName, DateTime birthDate, string mail, string password) : base(name, familyName, birthDate, mail, password) { }
    }
}