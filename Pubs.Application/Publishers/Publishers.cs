using Pubs.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Application.publishers
{
    public class GetPublisherByIdUseCase
    {
        private readonly IPublisherRepository _publisherRepository;
        
        public GetPublisherByIdUseCase(IPublisherRepository publisherRepository)
        {
            _publisherRepository = publisherRepository;
        }
        
        public async Task<Publisher?> ExecuteAsync(string publisherId , CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(publisherId))
            {
                throw new ArgumentException("Publisher ID cannot be null or empty.", nameof(publisherId));
            }
            
            var publisher = await _publisherRepository.GetByIdAsync(publisherId, cancellationToken);
            
            return publisher;
        }
    }

    public class CreatePublisherUseCase
    {
        private readonly IPublisherRepository _publisherRepository;

        public CreatePublisherUseCase(IPublisherRepository publisherRepository)
        {
            _publisherRepository = publisherRepository;
        }

        public async Task<Publisher> ExecuteAsync(Publisher publisher, CancellationToken cancellationToken)
        {
            if (publisher == null)
            {
                throw new ArgumentNullException(nameof(publisher), "Publisher cannot be null.");
            }
            
            await _publisherRepository.AddAsync(publisher, cancellationToken);

            return publisher;
        }

    }
}
