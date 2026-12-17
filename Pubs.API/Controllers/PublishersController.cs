using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pubs.API.Controllers.dto;
using Pubs.Application.publishers;
using Pubs.Application.Publishers.dto;
using Pubs.Domain;

namespace Pubs.API.Controllers
{
    [Route("api/publishers")]
    [ApiController]
    public class PublishersController : ControllerBase
    {
        private readonly UpdatePublisherUseCase _updatePublisherService;
        public PublishersController(UpdatePublisherUseCase updatePublisherService)
        {
            _updatePublisherService = updatePublisherService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PublisherResponse?>> GetPublisherById([FromServices] GetPublisherByIdUseCase publisherService, string id , CancellationToken cancellationToken)
        {
            Publisher? publisher = await publisherService.ExecuteAsync(id, cancellationToken);
            
            if (publisher == null)
            {
                return NotFound();
            }

            var response = PublisherResponse.FromDomain(publisher);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<PublisherResponse>> CreatePublisher([FromServices] CreatePublisherUseCase createPublisherService, [FromBody] PublisherRequest publisherRequest, CancellationToken cancellationToken)
        {
            Publisher publisher = publisherRequest.ToDomain();

            Publisher publisherCreated = await createPublisherService.ExecuteAsync(publisher, cancellationToken);

            var response = PublisherResponse.FromDomain(publisherCreated);
            
            return CreatedAtAction(nameof(GetPublisherById), new { id = publisherCreated.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PublisherResponse>> UpdatePublisher(string id, [FromBody] PublisherRequest publisherRequest, CancellationToken cancellationToken)
        {
            UpdatePublisherCommand updateCommand = publisherRequest.ToUpdateCommand(id);

            Publisher? updatedPublisher = await _updatePublisherService.ExecuteAsync(updateCommand, cancellationToken);

            if (updatedPublisher == null)
            {
                return NotFound();
            }

            var response = PublisherResponse.FromDomain(updatedPublisher);
            return Ok(response);
        }
    }
}
