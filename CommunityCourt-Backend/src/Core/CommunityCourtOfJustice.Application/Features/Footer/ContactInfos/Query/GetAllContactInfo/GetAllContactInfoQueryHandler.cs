using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Query.GetAllContactInfo {
    public class GetAllContactInfoQueryHandler : IRequestHandler<GetAllContactInfoQuery, IEnumerable<ContactInfoDto>> {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetAllContactInfoQueryHandler(IFooterRepository footerRepository, IMapper mapper) {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ContactInfoDto>> Handle(GetAllContactInfoQuery request, CancellationToken cancellationToken) {
            var getContactInfo = await _footerRepository.GetAllContactInfoAsync(request, cancellationToken);
            if (getContactInfo == null) {
                throw new Exception("Contact info not present");
            }
            var result = _mapper.Map<IEnumerable<ContactInfoDto>>(getContactInfo);
            return result;
        }
    }
}
