using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Command.DeleteBrowseCase
{
    public class DeleteBrowseCaseCommandHandler: IRequestHandler<DeleteBrowseCaseCommand, bool>
    {
        private readonly IBrowseCaseRepository _browseCaseRepository;

        public DeleteBrowseCaseCommandHandler(IBrowseCaseRepository browseCaseRepository)
        {
            _browseCaseRepository = browseCaseRepository;
        }

        public async Task<bool> Handle(DeleteBrowseCaseCommand request, CancellationToken cancellationToken)
        {
            var caseToDelete = await _browseCaseRepository.GetCaseByIdAsync(request.Id);
            if (caseToDelete == null)
            {
                return false; // Or throw an exception
            }

            await _browseCaseRepository.DeleteBrowseCaseAsync(request.Id);
            return true;
        }
    }
}
