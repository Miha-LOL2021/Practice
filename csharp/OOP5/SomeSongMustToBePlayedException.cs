using System;

namespace OOP5
{
    internal class SomeSongMustToBePlayedException : InvalidOperationException
    {
        public SomeSongMustToBePlayedException() : base() { }
        public SomeSongMustToBePlayedException(string msg) : base(msg) { }
        public SomeSongMustToBePlayedException(string msg, Exception inner) : base(msg, inner) { }
    }
}
