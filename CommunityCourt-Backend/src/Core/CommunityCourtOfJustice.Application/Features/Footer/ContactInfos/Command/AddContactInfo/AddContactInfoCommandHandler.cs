using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.AddContactInfo
{
    public class AddContactInfoCommandHandler : IRequestHandler<AddContactInfoCommand, AddContactInfoDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public AddContactInfoCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<AddContactInfoDto> Handle(AddContactInfoCommand request, CancellationToken cancellationToken)
        {
            var addResult = new ContactInfo();
            _mapper.Map(request.addContactInfoDto, addResult);
            await _footerRepository.AddContactInfoAsync(addResult);
            return request.addContactInfoDto;
        }
    }
}
