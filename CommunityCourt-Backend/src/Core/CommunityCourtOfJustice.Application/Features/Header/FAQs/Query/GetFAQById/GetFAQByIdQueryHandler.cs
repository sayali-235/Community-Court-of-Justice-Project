using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Query.GetFAQById
{
    public class GetFAQByIdQueryHandler : IRequestHandler<GetFAQByIdQuery,FAQDto>
    {
        private readonly IHeaderRepository _headerRepository;
        private readonly IMapper _mapper;

        public GetFAQByIdQueryHandler(IHeaderRepository headerRepository, IMapper mapper)
        {
            _headerRepository = headerRepository;
            _mapper = mapper;
        }

        public async Task<FAQDto> Handle(GetFAQByIdQuery request, CancellationToken cancellationToken)
        {
            var getFAQ = await _headerRepository.GetFAQByIdAsync(request.faqId);
            if (getFAQ == null)
            {
                throw new Exception("FAQ not found");
            }
            return _mapper.Map<FAQDto>(getFAQ);
        }
    }
}
