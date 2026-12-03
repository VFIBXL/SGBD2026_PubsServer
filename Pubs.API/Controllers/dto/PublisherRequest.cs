using Pubs.Domain;

namespace Pubs.API.Controllers.dto
{
    public record PublisherRequest(string Id, string Name, string ? City, string ? Country)
    {
        public Publisher ToDomain()
        {
            return Publisher.Create(Id, Name, City, Country);
        }
    }
}
