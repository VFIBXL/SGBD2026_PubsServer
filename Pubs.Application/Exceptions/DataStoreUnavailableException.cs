using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Application.Exceptions
{
    public class DataStoreUnavailableException : Exception
    {
        public DataStoreUnavailableException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
