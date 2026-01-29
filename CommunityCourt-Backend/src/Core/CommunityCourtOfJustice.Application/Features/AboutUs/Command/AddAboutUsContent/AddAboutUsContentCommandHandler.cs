using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Command.AddAboutUsContent
{
    public class AddAboutUsContentCommandHandler : IRequestHandler<AddAboutUsContentCommand, AddAboutUsContentDto>
    {
        readonly IAboutUsRepository _aboutRepository;
        readonly IMapper _mapper;

        public AddAboutUsContentCommandHandler(IAboutUsRepository aboutRepository, IMapper mapper)
        {
            _aboutRepository = aboutRepository;
            _mapper = mapper;
        }
        public async Task<AddAboutUsContentDto> Handle(AddAboutUsContentCommand request, CancellationToken cancellationToken)
        {
            var result = new AboutUsContent();
            _mapper.Map(request.addAboutUsContentDto,result);
            var addedContent = await _aboutRepository.AddAboutUsContentAsync(result);
            return request.addAboutUsContentDto;
        }
    }
}
