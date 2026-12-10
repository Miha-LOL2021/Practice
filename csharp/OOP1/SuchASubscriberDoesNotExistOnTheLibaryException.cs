using System;

namespace OOP1
{
    internal class SuchASubscriberDoesNotExistOnTheLibaryException : Exception
    {
        public SuchASubscriberDoesNotExistOnTheLibaryException(string message) : base(message) { }
        public SuchASubscriberDoesNotExistOnTheLibaryException(string message, Exception inner) : base(message, inner) { }
    }
}