using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Command.AddLegal
{
    public class AddLegalCommandHandler : IRequestHandler<AddLegalCommand,LegalDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public AddLegalCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<LegalDto> Handle(AddLegalCommand request, CancellationToken cancellationToken)
        {
            var legal = new Legal();
            _mapper.Map(request.legalDto, legal);
            await _footerRepository.AddLegalAsync(legal);
            return request.legalDto;
        }
    }
}
