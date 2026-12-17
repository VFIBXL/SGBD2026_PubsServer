using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Application.Publishers
{
    public interface IAuthorRepository
    {
        Task<bool> DeleteAuthorWithTitleLinksAsync(string authorId, CancellationToken cancellationToken);
    }
}
