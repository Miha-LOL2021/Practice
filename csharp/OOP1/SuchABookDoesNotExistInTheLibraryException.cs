using System;

namespace OOP1
{
    internal class SuchABookDoesNotExistInTheLibraryException : Exception
    {
        public SuchABookDoesNotExistInTheLibraryException(string message) : base(message) { }
        public SuchABookDoesNotExistInTheLibraryException(string message, Exception inner) : base(message, inner) { }
    }
}
