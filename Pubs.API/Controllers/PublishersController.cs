using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pubs.API.Controllers.dto;
using Pubs.Application.publishers;
using Pubs.Domain;

namespace Pubs.API.Controllers
{
    [Route("api/publishers")]
    [ApiController]
    public class PublishersController : ControllerBase
    {
        private readonly GetPublisherByIdUseCase _publisherService;
        private readonly CreatePublisherUseCase _createPublisherService;
        public PublishersController(GetPublisherByIdUseCase publisherService, CreatePublisherUseCase createPublisherService)
        {
            _publisherService = publisherService;
            _createPublisherService = createPublisherService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PublisherResponse?>> GetPublisherById(string id , CancellationToken cancellationToken)
        {
            Publisher? publisher = await _publisherService.ExecuteAsync(id, cancellationToken);
            
            if (publisher == null)
            {
                return NotFound();
            }

            var response = PublisherResponse.FromDomain(publisher);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<PublisherResponse>> CreatePublisher([FromBody] PublisherRequest publisherRequest, CancellationToken cancellationToken)
        {
            Publisher publisher = publisherRequest.ToDomain();

            Publisher publisherCreated = await _createPublisherService.ExecuteAsync(publisher, cancellationToken);

            var response = PublisherResponse.FromDomain(publisherCreated);
            
            return CreatedAtAction(nameof(GetPublisherById), new { id = publisherCreated.Id }, response);
        }
    }
}
