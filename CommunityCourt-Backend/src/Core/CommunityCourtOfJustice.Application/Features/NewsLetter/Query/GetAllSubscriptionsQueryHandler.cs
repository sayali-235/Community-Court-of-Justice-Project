using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContent;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetter.Query
{
    public class GetAllSubscriptionsQueryHandler : IRequestHandler<GetAllSubscriptionsQuery, IEnumerable<NewsLetterDto>>
    {
        private readonly INewsLetterSubscriptonRepository _newsLetterSubscriptonRepository;
        private readonly IMapper _mapper;
        public GetAllSubscriptionsQueryHandler(INewsLetterSubscriptonRepository newsLetterSubscriptonRepository, IMapper mapper)
        {
            _newsLetterSubscriptonRepository = newsLetterSubscriptonRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<NewsLetterDto>> Handle(GetAllSubscriptionsQuery request, CancellationToken cancellationToken)
        {
            //var getsubs = await _newsLetterSubscriptonRepository.GetAllSubscriptionEmailsAsync();
            //var allsubs = _mapper.Map<IEnumerable<NewsLetterDto>>(getsubs);
            //return allsubs;
            var allsubs = await _newsLetterSubscriptonRepository.SearchAsync(request, cancellationToken);
            return _mapper.Map<List<NewsLetterDto>>(allsubs);
        }
    }
}
