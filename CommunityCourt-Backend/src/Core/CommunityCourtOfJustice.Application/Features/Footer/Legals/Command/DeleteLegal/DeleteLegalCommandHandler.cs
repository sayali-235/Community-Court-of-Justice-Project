using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Command.DeleteLegal
{
    public class DeleteLegalCommandHandler : IRequestHandler<DeleteLegalCommand,bool>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public DeleteLegalCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(DeleteLegalCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _footerRepository.GetLegalByIdAsync(request.legalId);
            if (getContent != null)
            {

                var result = await _footerRepository.DeleteLegalAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
