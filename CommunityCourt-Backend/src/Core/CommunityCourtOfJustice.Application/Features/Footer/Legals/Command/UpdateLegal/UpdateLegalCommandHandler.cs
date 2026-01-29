using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Command.UpdateLegal
{
    public class UpdateLegalCommandHandler : IRequestHandler<UpdateLegalCommand,UpdateLegalDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public UpdateLegalCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<UpdateLegalDto> Handle(UpdateLegalCommand request, CancellationToken cancellationToken)
        {
            var getResult = await _footerRepository.GetLegalByIdAsync(request.legalId);
            if (getResult == null || getResult.IsDeleted == true)
            {
                throw new Exception("not found");
            }
            _mapper.Map(request.updateLegalDto, getResult);
            var result = await _footerRepository.UpdateLegalAsync(getResult);
            return request.updateLegalDto;
        }
    }
}
