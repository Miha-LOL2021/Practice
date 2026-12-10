using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    internal class AllIDIsAlreadyTakenException : Exception
    {
        public AllIDIsAlreadyTakenException(string message) : base(message) { }
        public AllIDIsAlreadyTakenException(string message, Exception inner) : base(message, inner) { }
    }
}
