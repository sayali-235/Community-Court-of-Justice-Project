using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Command.UpdateFAQ
{
    public class UpdateFAQCommandHandler : IRequestHandler<UpdateFAQCommand,UpdateFaqDto>
    {
        private readonly IHeaderRepository _headerRepository;
        private readonly IMapper _mapper;

        public UpdateFAQCommandHandler(IHeaderRepository headerRepository, IMapper mapper)
        {
            _headerRepository = headerRepository;
            _mapper = mapper;
        }

        public async Task<UpdateFaqDto> Handle(UpdateFAQCommand request, CancellationToken cancellationToken)
        {
            var getFAQ = await _headerRepository.GetFAQByIdAsync(request.faqId);
            if (getFAQ == null)
            {
                throw new Exception("FAQ not found");
            }
            _mapper.Map(request.updateFAQDto, getFAQ);
            await _headerRepository.UpdateFAQAsync(getFAQ);
            return request.updateFAQDto;
        }
    }
}
