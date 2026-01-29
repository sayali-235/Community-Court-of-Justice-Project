using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.UpdateContactInfo
{
    public class UpdateContactInfoCommandHandler : IRequestHandler<UpdateContactInfoCommand, UpdateContactInfoDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;
        public UpdateContactInfoCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<UpdateContactInfoDto> Handle(UpdateContactInfoCommand request, CancellationToken cancellationToken)
        {
            var getResult = await _footerRepository.GetContactInfoByIdAsync(request.contactinfoId);
            if (getResult == null || getResult.IsDeleted == true)
            {
                throw new Exception("not found");
            }
            _mapper.Map(request.UpdateContactInfoDto, getResult);
            var result = await _footerRepository.UpdateContactInfoAsync(getResult);
            return request.UpdateContactInfoDto;
        }
    }
}
