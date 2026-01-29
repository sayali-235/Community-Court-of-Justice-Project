using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.Query.GetHeader {
    public class GetAllHeaderQueryHandler : IRequestHandler<GetAllHeaderQuery, IEnumerable<HeaderDto>> {
        private readonly IHeaderRepository _headerRepository;
        private readonly IMapper _mapper;
        public GetAllHeaderQueryHandler(IHeaderRepository headerRepository, IMapper mapper) {
            _headerRepository = headerRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<HeaderDto>> Handle(GetAllHeaderQuery request, CancellationToken cancellationToken) {
            var allContent = await _headerRepository.GetAllHeaderAsync(request, cancellationToken);

            // Filter out records with IsDeleted == true
            //var filteredContent = allContent?.Where(c => c.IsDeleted == false).ToList();
            if (allContent == null) {
                throw new Exception("content not Found");
            }
            var contents = _mapper.Map<IEnumerable<HeaderDto>>(allContent);
            return contents;
        }
    }
}
