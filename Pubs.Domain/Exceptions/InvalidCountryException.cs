using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Domain.Exceptions
{
    internal class InvalidCountryException : DomainException
    {
        public InvalidCountryException(string message) : base(BuildMessage(message))
        {
        }

        private static string BuildMessage(string country)
        {
            var messageBuilder = new StringBuilder();
            messageBuilder.AppendLine($"Invalid country: {country}");
            messageBuilder.AppendLine("Country must be a valid ISO 3166-1 alpha-2 code.");
            return messageBuilder.ToString();
        }
    }
}
