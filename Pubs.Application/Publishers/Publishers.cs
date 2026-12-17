using Pubs.Application.Exceptions;
using Pubs.Application.Publishers.dto;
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

    public class UpdatePublisherUseCase
    {
        private readonly IPublisherRepository _publisherRepository;
        public UpdatePublisherUseCase(IPublisherRepository publisherRepository)
        {
            _publisherRepository = publisherRepository;
        }
        public async Task<Publisher?> ExecuteAsync(UpdatePublisherCommand updateCommand, CancellationToken cancellationToken)
        {
            if (updateCommand == null)
            {
                throw new ArgumentNullException(nameof(updateCommand), "Update command cannot be null.");
            }

            var existingPublisher = await _publisherRepository.GetByIdAsync(updateCommand.Id, cancellationToken);
            if (existingPublisher == null)
            {
                throw new NotFoundException($"Publisher with ID '{updateCommand.Id}' not found.");
            }

            // Create a new Publisher instance with updated values
            var updatedPublisher = Publisher.Create(
                existingPublisher.Id,
                updateCommand.Name ?? existingPublisher.Name,
                updateCommand.City ?? existingPublisher.City,
                updateCommand.Country ?? existingPublisher.Country
            );

            await _publisherRepository.UpdateAsync(updatedPublisher, cancellationToken);
            
            return updatedPublisher;
        }
    }
}
