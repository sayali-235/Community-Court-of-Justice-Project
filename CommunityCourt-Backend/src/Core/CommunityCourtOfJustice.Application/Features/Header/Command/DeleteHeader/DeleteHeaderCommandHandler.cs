using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Header.Command.DeleteAboutUsContent;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.Command.DeleteHeader {
    public class DeleteHeaderCommandHandler : IRequestHandler<DeleteHeaderCommand, bool> {
        private readonly IHeaderRepository _headerRepository;
        private readonly IMapper _mapper;

        public DeleteHeaderCommandHandler(IHeaderRepository headerRepository, IMapper mapper) {
            _headerRepository = headerRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteHeaderCommand request, CancellationToken cancellationToken) {
            var getContent = await _headerRepository.GetHeaderByIdAsync(request.headerId);
            if (getContent != null) {
                //_mapper.Map(request.updateHeaderDto, updatedContent);
                var result = await _headerRepository.DeleteHeaderAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
