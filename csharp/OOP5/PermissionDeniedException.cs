using System;

namespace OOP5
{
    internal class PermissionDeniedException : Exception
    {
        public PermissionDeniedException() : base() { }
        public PermissionDeniedException(string msg) : base(msg) { }
        public PermissionDeniedException(string msg, Exception inner) : base(msg, inner) { }
    }
}
