using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Query.GetAllTenders
{
    public class GetAllTendersQueryHandler : IRequestHandler<GetAllTendersQuery, IEnumerable<TendersDto>>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetAllTendersQueryHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TendersDto>> Handle(GetAllTendersQuery request, CancellationToken cancellationToken)
        {
            var getTenders = await _footerRepository.GetAllTendersAsync(request, cancellationToken);
            if (getTenders == null)
            {
                throw new Exception("Tenders not present");
            }
            var result = _mapper.Map<IEnumerable<TendersDto>>(getTenders);
            return result;
        }
    }
}
