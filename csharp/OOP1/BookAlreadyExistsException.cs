using System;

namespace OOP1
{
    internal class BookAlreadyExistsException : Exception
    {
        public BookAlreadyExistsException(string message) : base(message) { }
        public BookAlreadyExistsException(string message, Exception inner) : base(message, inner) { }
    }
}
