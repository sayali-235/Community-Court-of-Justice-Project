using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAllAboutUsSections
{
    public class GetAllAboutUsSectionsQueryHandler : IRequestHandler<GetAllAboutUsSectionsQuery, IEnumerable<GetAllAboutUsSectionDto>>
    {
        private readonly IAboutUsRepository _aboutUsRepository;
        private readonly IMapper _mapper;
        public GetAllAboutUsSectionsQueryHandler(IAboutUsRepository aboutUsRepository, IMapper mapper)
        {
            _aboutUsRepository = aboutUsRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetAllAboutUsSectionDto>> Handle(GetAllAboutUsSectionsQuery request, CancellationToken cancellationToken)
        {
            var sections = await _aboutUsRepository.GetAllAboutUsSectionsAsync();
            var filteredSection = sections?.Where(c => c.IsDeleted == false).ToList();
            if (filteredSection == null)
            {
                throw new Exception("sections not found");
            }
            var getSection = _mapper.Map<IEnumerable<GetAllAboutUsSectionDto>>(filteredSection);
            return getSection;
        }
    }
}
