using Pubs.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Domain
{
    public class Publisher
    {
        public string Id { get; }
        public string Name { get; }
        public string ?City { get; }
        public string Country { get; }

        private Publisher(string id, string name, string? city, string country)
        {
            Id = id;
            Name = name;
            City = city;
            Country = country;
        }

        public static Publisher Create(string id, string name, string? city, string? country)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Length != 4)
            {
                throw new ArgumentException("Publisher ID must be a 4-character string.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidLastNameException(name);
                    //ArgumentException("Publisher name cannot be null or empty.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(country))
            {
                throw new InvalidCountryException(country);
                //throw new ArgumentException("Publisher country cannot be null or empty.", nameof(country));
            }

            return new Publisher(id, name, city, country);
        }

    }
}
