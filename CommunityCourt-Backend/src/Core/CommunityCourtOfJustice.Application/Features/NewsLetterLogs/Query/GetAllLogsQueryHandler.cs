using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Query
{
    public class GetAllLogsQueryHandler : IRequestHandler<GetAllLogsQuery, IEnumerable<NewsletterSubscriptionLog>>
    {
        private readonly INewsLetterLoggingRepository _newsLetterLoggingRepository;
        private readonly IMapper _mapper;
        public GetAllLogsQueryHandler(INewsLetterLoggingRepository newsLetterLoggingRepository, IMapper mapper)
        {
            _newsLetterLoggingRepository = newsLetterLoggingRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<NewsletterSubscriptionLog>> Handle(GetAllLogsQuery request, CancellationToken cancellationToken)
        {
            var getlogs = await _newsLetterLoggingRepository.GetAllLoggsAsync(request);
            var alllogs = _mapper.Map<IEnumerable<NewsletterSubscriptionLog>>(getlogs);
            return alllogs;
        }
    }
}
