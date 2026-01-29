using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Query.GetAllQuickLinks
{
    public class GetAllQuickLinksQueryHandler : IRequestHandler<GetAllQuickLinksQuery, IEnumerable<QuickLinkDto>>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetAllQuickLinksQueryHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<QuickLinkDto>> Handle(GetAllQuickLinksQuery request, CancellationToken cancellationToken)
        {
            var getQuickLinks = await _footerRepository.GetQuickLinksAsync(request, cancellationToken);
            if (getQuickLinks == null)
            {
                throw new Exception("Quick Links not present");
            }
            var result = _mapper.Map<IEnumerable<QuickLinkDto>>(getQuickLinks);
            return result;
        }
    }
}
