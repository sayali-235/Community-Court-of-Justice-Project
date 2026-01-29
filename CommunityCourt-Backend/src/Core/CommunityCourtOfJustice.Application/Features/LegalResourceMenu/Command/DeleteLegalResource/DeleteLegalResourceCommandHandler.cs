using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Command.DeleteLegalResource
{
    public class DeleteLegalResourceCommandHandler : IRequestHandler<DeleteLegalResourceCommand, bool>
    {
        readonly IMapper _mapper;
        readonly ILegalResourcesRepository _legalResourcesRepository;

        public DeleteLegalResourceCommandHandler(IMapper mapper,ILegalResourcesRepository legalResourcesRepository)
        {
            _legalResourcesRepository = legalResourcesRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteLegalResourceCommand request, CancellationToken cancellationToken)
        { 
            var getContent = await _legalResourcesRepository.GetLegalResourceByIdAsync(request.legalResourceId);
            if (getContent != null)
            {
                var result = await _legalResourcesRepository.DeleteLegalResourceAsync(getContent);
                return result;
            }
            return false;

            
        }
    }
}
