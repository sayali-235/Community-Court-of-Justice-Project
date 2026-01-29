using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Command.DeleteAboutUsContent
{
    public class DeleteAboutUsContentCommandHandler : IRequestHandler<DeleteAboutUsContentCommand, bool>
    {
        private readonly IAboutUsRepository _aboutRepository;
        private readonly IMapper _mapper;

        public DeleteAboutUsContentCommandHandler(IAboutUsRepository aboutRepository, IMapper mapper)
        {
            _aboutRepository = aboutRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteAboutUsContentCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _aboutRepository.GetAboutUsContentByIdAsync(request.aboutUsContentId);
            if (getContent != null)
            {
                
                var result = await _aboutRepository.DeleteAboutUsContentAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
