using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.UpdateContactInfo;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.UpdateQuickLink
{
    public class UpdateQuickLinkCommandHandler : IRequestHandler<UpdateQuickLinkCommand, UpdateQuickLinkDto>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;
        public UpdateQuickLinkCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<UpdateQuickLinkDto> Handle(UpdateQuickLinkCommand request, CancellationToken cancellationToken)
        {
             var getResult = await _footerRepository.GetQuickLinkByIdAsync(request.quickLinkId);
            if (getResult == null || getResult.IsDeleted == true)
            {
                throw new Exception("not found");
            }
            _mapper.Map(request.updateQuickLinkDto, getResult);
            var result = await _footerRepository.UpdateQuickLinkAsync(getResult);
            return request.updateQuickLinkDto;
        }
    }
}
