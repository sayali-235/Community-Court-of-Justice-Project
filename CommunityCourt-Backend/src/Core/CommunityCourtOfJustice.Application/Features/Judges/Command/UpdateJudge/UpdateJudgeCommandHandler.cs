using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Judges.Command.UpdateJudge
{
    public class UpdateJudgeCommandHandler : IRequestHandler<UpdateJudgeCommand, UpdateJudgeDto>
    {
        readonly IMapper _mapper;
        readonly IJudgeRepository _judgeRepository;
        public UpdateJudgeCommandHandler(IMapper mapper, IJudgeRepository judgeRepository)
        {
            _judgeRepository = judgeRepository;
            _mapper = mapper;
        }
        public async Task<UpdateJudgeDto> Handle(UpdateJudgeCommand request, CancellationToken cancellationToken)
        { 
            var updatedContent = await _judgeRepository.GetJudgeByIdAsync(request.judgeId);
            if (updatedContent == null)
            {
                throw new Exception("content not found");
            }
            _mapper.Map(request.updateJudgeDto, updatedContent);
            var result = await _judgeRepository.UpdateJudgeAsync(updatedContent);
            return request.updateJudgeDto;
        }
    }
}
