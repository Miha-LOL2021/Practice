using System;

namespace OOP1
{
    internal class SubscriberAlreadyExistsException : Exception
    {
        public SubscriberAlreadyExistsException(string message) : base(message) { }
        public SubscriberAlreadyExistsException(string message, Exception inner) : base(message, inner) { }
    }
}
