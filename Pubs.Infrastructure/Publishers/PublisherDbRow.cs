using Pubs.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Infrastructure.Publishers
{
    public class PublisherDbRow
    {
        public string Pub_id { get; set; }
        public string Pub_name { get; set; }
        public string? City { get; set; }
        public string Country { get; set; }
        
        public Publisher ToDomain()
        {
            return Publisher.Create(Pub_id, Pub_name, City, Country);
        }
    }
}
