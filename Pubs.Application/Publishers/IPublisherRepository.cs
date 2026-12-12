using Pubs.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Application.publishers
{
    public interface IPublisherRepository
    {
        Task<Publisher ?> GetByIdAsync(string publisherId, CancellationToken cancellationToken);
        Task AddAsync(Publisher publisher, CancellationToken cancellationToken);
        Task UpdateAsync(Publisher publisher, CancellationToken cancellationToken);
    }
}
