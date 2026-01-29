using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetter.Command.AddSubscribe
{
    public class AddSubscribeCommandHandler : IRequestHandler<AddSubscribeCommand, string>
    {
        private readonly INewsLetterSubscriptonRepository _newsLetterSubscriptonRepository;
        private readonly IMapper _mapper;
        public AddSubscribeCommandHandler(INewsLetterSubscriptonRepository newsLetterSubscriptonRepository, IMapper mapper)
        {   
            _newsLetterSubscriptonRepository = newsLetterSubscriptonRepository;
            _mapper = mapper;
        }

        public async Task<string> Handle(AddSubscribeCommand request, CancellationToken cancellationToken)
        {
            var email = request.newsLetterDto.Email;

            // Check if the email already exists in the system
            var existingSub = await _newsLetterSubscriptonRepository.GetSubscriptionByEmailAsync(email);

            if (existingSub != null)
            {
                if (!existingSub.IsDeleted)
                {
                    // Already actively subscribed
                    return "You are already subscribed.";
                }

                // Email exists but previously deleted — add as new subscription
                var newSubscription = new NewsletterSubscription
                {
                    Name = request.newsLetterDto.Name,
                    Email = request.newsLetterDto.Email,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                };

                await _newsLetterSubscriptonRepository.SubscribeAsync(newSubscription);
                return "Subscription successful!";
            }

            // New subscription
            var subscription = new NewsletterSubscription
            {
                Name = request.newsLetterDto.Name,
                Email = request.newsLetterDto.Email,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await _newsLetterSubscriptonRepository.SubscribeAsync(subscription);
            return "Subscription successful!";
        }

    }
}
