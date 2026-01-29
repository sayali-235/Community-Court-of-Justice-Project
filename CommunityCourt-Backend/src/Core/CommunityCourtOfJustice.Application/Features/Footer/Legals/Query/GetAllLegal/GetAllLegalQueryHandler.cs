using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Query.GetAllLegal
{
    internal class GetAllLegalQueryHandler : IRequestHandler<GetAllLegalQuery, IEnumerable<LegalDto>>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetAllLegalQueryHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LegalDto>> Handle(GetAllLegalQuery request, CancellationToken cancellationToken)
        {
            var getContactInfo = await _footerRepository.GetAllLegalAsync(request, cancellationToken);
            if (getContactInfo == null)
            {
                throw new Exception("Contact info not present");
            }
            var result = _mapper.Map<IEnumerable<LegalDto>>(getContactInfo);
            return result;
        }
    }
}
