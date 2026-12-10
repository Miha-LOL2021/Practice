using System;

namespace OOP5
{
    internal sealed class PremiumUser : User
    {
        protected override bool CanGoToPreviousSong => true;
        protected override int HowManySongsCanUserAddToFavorite => 10000;

        public PremiumUser(string name, string familyName, DateTime birthDate, string mail, string password) : base(name, familyName, birthDate, mail, password) { }
    }
}
