using System;

namespace OOP5
{
    internal class LoginFailedException : Exception
    {
        public LoginFailedException() : base() { }
        public LoginFailedException(string msg) : base(msg) { }
        public LoginFailedException(string msg, Exception inner) : base(msg, inner) { }
    }
}
