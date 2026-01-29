using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.DeleteContactInfo;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.DeleteQuickLink
{
    public class DeleteQuickLinkCommandHandler : IRequestHandler<DeleteQuickLinkCommand, bool>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public DeleteQuickLinkCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(DeleteQuickLinkCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _footerRepository.GetQuickLinkByIdAsync(request.quickLinkId);
            if (getContent != null)
            {
                var result = await _footerRepository.DeleteQuickLinkAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
