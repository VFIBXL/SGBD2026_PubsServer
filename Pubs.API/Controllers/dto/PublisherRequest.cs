using Pubs.Application.Publishers.dto;
using Pubs.Domain;

namespace Pubs.API.Controllers.dto
{
    public record PublisherRequest(string Id, string Name, string ? City, string ? Country)
    {
        public Publisher ToDomain()
        {
            return Publisher.Create(Id, Name, City, Country);
        }

        public UpdatePublisherCommand ToUpdateCommand(string id)
        {
            return new UpdatePublisherCommand(id, Name, City, Country);
        }
    }
}
