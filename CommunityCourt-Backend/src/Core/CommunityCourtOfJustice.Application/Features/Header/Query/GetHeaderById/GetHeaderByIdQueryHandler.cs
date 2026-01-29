using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.Query.GetHeaderById {
    public class GetHeaderByIdQueryHandler : IRequestHandler<GetHeaderByIdQuery, HeaderDto> {
        private readonly IHeaderRepository _headerRepository;
        private readonly IMapper _mapper;

        public GetHeaderByIdQueryHandler(IHeaderRepository headerRepository, IMapper mapper) {
            _headerRepository = headerRepository;
            _mapper = mapper;
        }
        public async Task<HeaderDto> Handle(GetHeaderByIdQuery request, CancellationToken cancellationToken) {
            var content = await _headerRepository.GetHeaderByIdAsync(request.headerId);
            if (content == null) {
                throw new Exception("event not found");
            }
            var getContents = _mapper.Map<HeaderDto>(content);
            return getContents;
        }
    }
}
