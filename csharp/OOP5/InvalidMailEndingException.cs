using System;

namespace OOP5
{
    internal class InvalidMailEndingException : ArgumentException
    {
        public InvalidMailEndingException() : base() { }
        public InvalidMailEndingException(string msg) : base(msg) { }
        public InvalidMailEndingException(string msg, string paramName) : base(msg, paramName) { }
        public InvalidMailEndingException(string msg, Exception inner) : base(msg, inner) { }
    }
}