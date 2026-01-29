using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Command.DeleteNewsAndUpdates
{
    public class DeleteNewsAndUpdateCommandHandler : IRequestHandler<DeleteNewsAndUpdateCommand, bool>
    {
        private readonly INewsAndUpdatesRepository _newsAndUpdatesRepository;

        public DeleteNewsAndUpdateCommandHandler(INewsAndUpdatesRepository newsAndUpdatesRepository)
        {
            _newsAndUpdatesRepository = newsAndUpdatesRepository;
        }

        public async Task<bool> Handle(DeleteNewsAndUpdateCommand request, CancellationToken cancellationToken)
        {
            var newsItem = await _newsAndUpdatesRepository.GetByIdAsync(request.Id, cancellationToken);

            if (newsItem == null || newsItem.IsDeleted)
            {
                return false; // Return false if the item doesn't exist or is already deleted
            }

            // Perform soft delete
            await _newsAndUpdatesRepository.SoftDeleteAsync(request.Id, cancellationToken);
            return true; // Return true if deletion was successful
        }
    }
}
