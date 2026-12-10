using System;

namespace OOP5
{
    internal sealed class AdminUser : User
    {
        protected override bool CanGoToPreviousSong => true;
        protected override bool CanManageSongs => true;
        protected override int HowManySongsCanUserAddToFavorite => 10000;

        public AdminUser(string name, string familyName, DateTime birthDate, string mail, string password) : base(name, familyName, birthDate, mail, password) { }
    }
}
