using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Judges.Command.AddJudge
{
    public class AddJudgeCommandHandler : IRequestHandler<AddJudgeCommand, AddJudgeDto>
    {
        readonly IMapper _mapper;
        readonly IJudgeRepository _judgeRepository;
        public AddJudgeCommandHandler(IJudgeRepository judgeRepository, IMapper mapper)
        {
            _judgeRepository = judgeRepository;
            _mapper = mapper;
        }
        public async Task<AddJudgeDto> Handle(AddJudgeCommand request, CancellationToken cancellationToken)
        { 
            var result = new Judge();
            _mapper.Map(request.addJudgeDto, result);
            var addedJudge = await _judgeRepository.AddJudgeAsync(result);
            return request.addJudgeDto;
        }
    }
}
