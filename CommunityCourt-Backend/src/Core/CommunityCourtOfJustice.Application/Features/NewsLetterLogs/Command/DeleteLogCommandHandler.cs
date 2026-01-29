using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Command.DeleteSubscription;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Command
{
    public class DeleteLogCommandHandler : IRequestHandler<DeleteLogCommand, bool>
    {
        private readonly INewsLetterLoggingRepository _newsLetterLoggingRepository;
        private readonly IMapper _mapper;
        public DeleteLogCommandHandler(INewsLetterLoggingRepository newsLetterLoggingRepository, IMapper mapper)
        {
            _newsLetterLoggingRepository = newsLetterLoggingRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteLogCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _newsLetterLoggingRepository.GetNewsLetterLogByIdAsync(request.logId);
            if (getContent != null)
            {

                var result = await _newsLetterLoggingRepository.DeleteNewsLetterLogAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
