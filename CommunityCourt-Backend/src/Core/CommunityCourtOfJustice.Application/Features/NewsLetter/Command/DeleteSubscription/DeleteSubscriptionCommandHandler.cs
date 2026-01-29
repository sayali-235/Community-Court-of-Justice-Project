using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.AboutUs.Command.DeleteAboutUsContent;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetter.Command.DeleteSubscription
{
    public class DeleteSubscriptionCommandHandler : IRequestHandler<DeleteSubscriptionCommand, bool>
    {
        private readonly INewsLetterSubscriptonRepository _newsLetterSubscriptonRepository;
        private readonly IMapper _mapper;
        public DeleteSubscriptionCommandHandler(INewsLetterSubscriptonRepository newsLetterSubscriptonRepository, IMapper mapper)
        {
            _newsLetterSubscriptonRepository = newsLetterSubscriptonRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteSubscriptionCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _newsLetterSubscriptonRepository.GetNewsLetterSubscriptionByIdAsync(request.subscriptionId);
            if (getContent != null)
            {

                var result = await _newsLetterSubscriptonRepository.DeleteSubscriptionAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
