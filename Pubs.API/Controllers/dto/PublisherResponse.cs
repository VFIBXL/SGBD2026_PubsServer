using Pubs.Domain;

namespace Pubs.API.Controllers.dto
{
    public record PublisherResponse(string Id,
        string Name, string Location
    )
    {
        public static PublisherResponse FromDomain(Publisher publisher)
        {
            return new PublisherResponse(
                publisher.Id,
                publisher.Name,
                publisher.City + ", " + publisher.Country
            );
        }
    }
}
