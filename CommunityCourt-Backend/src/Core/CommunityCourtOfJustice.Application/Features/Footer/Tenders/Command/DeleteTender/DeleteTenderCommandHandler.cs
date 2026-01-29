using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Command.DeleteTender
{
    public class DeleteTenderCommandHandler : IRequestHandler<DeleteTenderCommand,bool>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public DeleteTenderCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(DeleteTenderCommand request, CancellationToken cancellationToken)
        {
            var getTender = await _footerRepository.GetTenderByIdAsync(request.tenderId);
            if (getTender == null)
            {
                throw new Exception("not found");
            }
            return await _footerRepository.DeleteTenderAsync(getTender);
        }
    }
}
