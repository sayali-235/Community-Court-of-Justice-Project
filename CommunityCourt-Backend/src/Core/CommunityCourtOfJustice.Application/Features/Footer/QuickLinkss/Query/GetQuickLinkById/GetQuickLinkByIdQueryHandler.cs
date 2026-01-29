using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Query.GetContactInfoById;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Query.GetQuickLinkById
{
    public class GetQuickLinkByIdQueryHandler : IRequestHandler<GetQuickLinkByIdQuery, QuickLinkDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetQuickLinkByIdQueryHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<QuickLinkDto> Handle(GetQuickLinkByIdQuery request, CancellationToken cancellationToken)
        {
            var getResult = await _footerRepository.GetQuickLinkByIdAsync(request.quickLinkId);
            if (getResult == null)
            {
                throw new Exception("not found");
            }
            var result = _mapper.Map<QuickLinkDto>(getResult);
            return result;
        }
    }
}
