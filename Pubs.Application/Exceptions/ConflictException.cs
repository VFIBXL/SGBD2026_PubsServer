using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Application.Exceptions
{
    public class ConflictException : Exception
    {
        public ConflictException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
