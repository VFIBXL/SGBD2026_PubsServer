using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Application.Publishers
{
    public class DeleteAuthorUseCase
    {
        private readonly IAuthorRepository _authorRepository;

        public DeleteAuthorUseCase(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task Execute(string authorId, CancellationToken cancellationToken)
        {
            // Logic to delete an author by their ID
            // This could involve calling a repository or service to perform the deletion
            await _authorRepository.DeleteAuthorWithTitleLinksAsync(authorId, cancellationToken);
            Console.WriteLine($"Author with ID {authorId} has been deleted.");
        }
    }
}
