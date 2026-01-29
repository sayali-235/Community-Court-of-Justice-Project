using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Command.DeleteFAQ
{
    public class DeleteFAQCommandHandler : IRequestHandler<DeleteFAQCommand,bool>
    {
        private readonly IHeaderRepository _headerRepository;
        private readonly IMapper _mapper;

        public DeleteFAQCommandHandler(IHeaderRepository headerRepository, IMapper mapper)
        {
            _headerRepository = headerRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(DeleteFAQCommand request, CancellationToken cancellationToken)
        {
            var getFAQ = await _headerRepository.GetFAQByIdAsync(request.faqId);
            if (getFAQ == null)
            {
                throw new Exception("FAQ not Found");
            }
            return await _headerRepository.DeleteFAQAsync(getFAQ);
        }
    }
}
