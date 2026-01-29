using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.DeleteContactInfo
{
    public class DeleteContactInfoCommandHandler : IRequestHandler<DeleteContactInfoCommand, bool>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public DeleteContactInfoCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteContactInfoCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _footerRepository.GetContactInfoByIdAsync(request.contactInfoId);
            if (getContent != null)
            {

                var result = await _footerRepository.DeleteContactInfoAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
