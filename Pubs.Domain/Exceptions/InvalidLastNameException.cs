using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Domain.Exceptions
{
    public class InvalidLastNameException : DomainException
    {
        public InvalidLastNameException(string message) : base(BuildMessage(message))
        {
        }

        private static string BuildMessage(string lastName)
        {
            var messageBuilder = new StringBuilder();
            messageBuilder.AppendLine($"Invalid last name: {lastName}");
            messageBuilder.AppendLine("Last name must be at least 2 characters long and contain only letters.");
            return messageBuilder.ToString();
        }

    }
}
