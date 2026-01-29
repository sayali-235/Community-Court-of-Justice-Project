using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Judges.Command.DeleteJudge
{
    public class DeleteJudgeCommandHandler : IRequestHandler<DeleteJudgeCommand, bool>
    {
        readonly IMapper _mapper;
        readonly IJudgeRepository _judgeRepository;
        public DeleteJudgeCommandHandler(IJudgeRepository judgeRepository,IMapper mapper)
        {
            _judgeRepository = judgeRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteJudgeCommand request, CancellationToken cancellationToken)
        { 
            var getContent = await _judgeRepository.GetJudgeByIdAsync(request.judgeId);
            if (getContent != null)
            {
                var result = await _judgeRepository.DeletedJudgeAsync(getContent);
                return result;
            }
            return false;

        }
    }
}
