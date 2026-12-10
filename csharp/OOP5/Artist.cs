using System;

namespace OOP5
{
    internal class Artist : Creator 
    {
        public Artist(string name, string familyName, DateTime birthDate) : base(name, familyName, birthDate) { }
    }
}
