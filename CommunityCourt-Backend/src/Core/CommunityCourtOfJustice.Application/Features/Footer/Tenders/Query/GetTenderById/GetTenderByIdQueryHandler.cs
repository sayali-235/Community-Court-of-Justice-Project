using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Query.GetTenderById
{
    public class GetTenderByIdQueryHandler : IRequestHandler<GetTenderByIdQuery,TendersDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetTenderByIdQueryHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<TendersDto> Handle(GetTenderByIdQuery request, CancellationToken cancellationToken)
        {
            var getTender = await _footerRepository.GetTenderByIdAsync(request.tenderId);
            if (getTender == null)
            {
                throw new Exception("not found");
            }
            return _mapper.Map<TendersDto>(getTender);
        }
    }
}
