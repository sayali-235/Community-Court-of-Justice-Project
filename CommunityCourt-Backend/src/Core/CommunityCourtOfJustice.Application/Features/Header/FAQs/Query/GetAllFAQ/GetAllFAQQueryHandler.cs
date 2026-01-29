using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Query.GetAllFAQ
{
    public class GetAllFAQQueryHandler : IRequestHandler<GetAllFAQQuery,IEnumerable<FAQDto>>
    {
        private readonly IHeaderRepository _headerRepository;
        private readonly IMapper _mapper;

        public GetAllFAQQueryHandler(IHeaderRepository headerRepository, IMapper mapper)
        {
            _headerRepository = headerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FAQDto>> Handle(GetAllFAQQuery request, CancellationToken cancellationToken)
        {
            var getFAQs = await _headerRepository.GetAllFAQsAsync(request);
            if (getFAQs == null)
            {
                throw new Exception("FAQs not found");
            }
            return _mapper.Map<IEnumerable<FAQDto>>(getFAQs);
        }
    }
}
