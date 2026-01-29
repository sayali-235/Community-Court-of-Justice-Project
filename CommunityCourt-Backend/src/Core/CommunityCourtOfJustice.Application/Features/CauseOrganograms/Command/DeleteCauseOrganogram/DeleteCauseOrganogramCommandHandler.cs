using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.CauseOrganograms.Command.DeleteCauseOrganogram
{
    public class DeleteCauseOrganogramCommandHandler : IRequestHandler<DeleteCauseOrganogramCommand, bool>
    {
        private readonly IMapper _mapper;
        private readonly ICauseOrganogramRepository _causeOrganogramRepository;
        public DeleteCauseOrganogramCommandHandler(IMapper mapper,ICauseOrganogramRepository causeOrganogramRepository)
        {
            _causeOrganogramRepository = causeOrganogramRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteCauseOrganogramCommand request, CancellationToken cancellationToken)
        { 
            var getContent = await _causeOrganogramRepository.GetCauseOrganogramByIdAsync(request.causeOrganogramId);
            if (getContent != null)
            {
                var result = await _causeOrganogramRepository.DeleteCauseOrganogramAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
