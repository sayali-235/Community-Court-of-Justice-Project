using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.AddQuickLink {
    public class AddQuickLinkCommandHandler : IRequestHandler<AddQuickLinkCommand, AddQuickLinkDto> {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public AddQuickLinkCommandHandler(IFooterRepository footerRepository, IMapper mapper) {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<AddQuickLinkDto> Handle(AddQuickLinkCommand request, CancellationToken cancellationToken) {
            var addResult = new QuickLink();
            _mapper.Map(request.quickLinkDto, addResult);
            await _footerRepository.AddQuickLinksAsync(addResult);
            return request.quickLinkDto;
        }
    }
}
