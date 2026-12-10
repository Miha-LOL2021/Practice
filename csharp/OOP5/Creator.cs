using System;

namespace OOP5
{
    internal abstract class Creator : Person
    {
        public Creator(string name, string familyName, DateTime birthDate) : base(name, familyName, birthDate) { }
    }
}
