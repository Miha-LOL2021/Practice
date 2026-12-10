using System;

namespace OOP5
{
    internal class SomePlaylistMustToBeChosenException : InvalidOperationException
    {
        public SomePlaylistMustToBeChosenException() : base() { }
        public SomePlaylistMustToBeChosenException(string msg) : base(msg) { }
        public SomePlaylistMustToBeChosenException(string msg, Exception inner) : base(msg, inner) { }
    }
}
