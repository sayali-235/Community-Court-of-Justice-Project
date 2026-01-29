using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Query.GetContactInfoById
{
    public class GetContactInfoByIdQueryHandler : IRequestHandler<GetContactInfoByIdQuery, ContactInfoDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetContactInfoByIdQueryHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<ContactInfoDto> Handle(GetContactInfoByIdQuery request, CancellationToken cancellationToken)
        {
            var getResult = await _footerRepository.GetContactInfoByIdAsync(request.contactInfoId);
            if(getResult == null)
            {
                throw new Exception("not found");
            }
            var result = _mapper.Map<ContactInfoDto>(getResult);
            return result;
        }
    }
}
