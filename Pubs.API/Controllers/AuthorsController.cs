using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pubs.Application.Publishers;

namespace Pubs.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly DeleteAuthorUseCase _deleteAuthorUseCase;
        public AuthorsController(DeleteAuthorUseCase deleteAuthorUseCase)
        {
            _deleteAuthorUseCase = deleteAuthorUseCase;
        }   

        [HttpDelete("{authorId}")]
        public async Task<IActionResult> DeleteAuthor(string authorId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(authorId))
            {
                return BadRequest("Author ID cannot be null or empty.");
            }
            await _deleteAuthorUseCase.Execute(authorId, cancellationToken);
            return NoContent(); // Return 204 No Content on successful deletion
        }
    }
}
