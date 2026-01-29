using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Command.AddFAQ
{
    public class AddFAQCommandHandler : IRequestHandler<AddFAQCommand,AddFAQDto>
    {
        private readonly IHeaderRepository _headerRepository;
        private readonly IMapper _mapper;

        public AddFAQCommandHandler(IHeaderRepository headerRepository, IMapper mapper)
        {
            _headerRepository = headerRepository;
            _mapper = mapper;
        }

        public async Task<AddFAQDto> Handle(AddFAQCommand request, CancellationToken cancellationToken)
        {
            var faq = new FAQ();
            _mapper.Map(request.addFaqDto, faq);
            await _headerRepository.AddFAQAsync(faq);
            return request.addFaqDto;
        }
    }
}
