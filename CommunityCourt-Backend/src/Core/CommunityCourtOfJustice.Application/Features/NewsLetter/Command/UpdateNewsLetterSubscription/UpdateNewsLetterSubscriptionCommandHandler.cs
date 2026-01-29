using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.UpdateContactInfo;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetter.Command.UpdateNewsLetterSubscription
{
    public class UpdateNewsLetterSubscriptionCommandHandler : IRequestHandler<UpdateNewsLetterSubscriptionCommand, NewsLetterDto>
    {
        private readonly INewsLetterSubscriptonRepository _newsLetterSubscriptonRepository;
        private readonly IMapper _mapper;
        public UpdateNewsLetterSubscriptionCommandHandler(INewsLetterSubscriptonRepository newsLetterSubscriptonRepository, IMapper mapper)
        {
            _newsLetterSubscriptonRepository = newsLetterSubscriptonRepository;
            _mapper = mapper;
        }
        public async Task<NewsLetterDto> Handle(UpdateNewsLetterSubscriptionCommand request, CancellationToken cancellationToken)
        {
            var getResult = await _newsLetterSubscriptonRepository.GetNewsLetterSubscriptionByIdAsync(request.newsLetterId);
            if (getResult == null || getResult.IsDeleted == true)
            {
                throw new Exception("not found");
            }
            _mapper.Map(request.newsLetterDto, getResult);
            var result = await _newsLetterSubscriptonRepository.UpdateNewsLetterSubscriptionAsync(getResult);
            return request.newsLetterDto;
        }
    }
}
