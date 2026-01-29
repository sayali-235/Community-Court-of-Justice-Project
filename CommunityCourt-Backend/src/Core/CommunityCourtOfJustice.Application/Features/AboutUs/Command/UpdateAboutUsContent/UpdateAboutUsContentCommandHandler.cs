using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Command.UpdateAboutUsContent
{
    public class UpdateAboutUsContentCommandHandler : IRequestHandler<UpdateAboutUsContentCommand, UpdateAboutUsContentDto>
    {
        private readonly IAboutUsRepository _aboutRepository;
        private readonly IMapper _mapper;

        public UpdateAboutUsContentCommandHandler(IAboutUsRepository aboutRepository, IMapper mapper)
        {
            _aboutRepository = aboutRepository;
            _mapper = mapper;
        }
        public async Task<UpdateAboutUsContentDto> Handle(UpdateAboutUsContentCommand request, CancellationToken cancellationToken)
        {
            var updatedContent = await _aboutRepository.GetAboutUsContentByIdAsync (request.aboutUsContentId);
            if (updatedContent==null || updatedContent.IsDeleted == true)
            {
                throw new Exception("content not present");
            }
            _mapper.Map(request.updateAboutUsContentDto, updatedContent);
            var result = await _aboutRepository.UpdateAboutUsContentAsync(updatedContent);
            return request.updateAboutUsContentDto;
        }
    }
}
