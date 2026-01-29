using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Query.GetLegalById
{
    public class GetLegalByIdQueryHandler : IRequestHandler<GetLegalByIdQuery,LegalDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public GetLegalByIdQueryHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<LegalDto> Handle(GetLegalByIdQuery request, CancellationToken cancellationToken)
        {
            var getResult = await _footerRepository.GetLegalByIdAsync(request.legalId);
            if (getResult == null)
            {
                throw new Exception("not found");
            }
            var result = _mapper.Map<LegalDto>(getResult);
            return result;
        }
    }
}
