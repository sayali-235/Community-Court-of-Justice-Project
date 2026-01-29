using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Judges.Query.GetJudgeById
{
    public class GetJudgeByIdQueryHandler : IRequestHandler<GetJudgeByIdQuery, JudgeDto>
    {
        readonly IMapper _mapper;
        readonly IJudgeRepository _judgeRepository;
        public GetJudgeByIdQueryHandler(IJudgeRepository judgeRepository, IMapper mapper)
        {
            _judgeRepository = judgeRepository;
            _mapper = mapper;
        }
        public async Task<JudgeDto> Handle(GetJudgeByIdQuery request, CancellationToken cancellationToken)
        { 
            var content = await _judgeRepository.GetJudgeByIdAsync(request.judgeId);
            if (content == null)
            {
                throw new Exception("Content not found");
            }
            var getContents=_mapper.Map<JudgeDto>(content);
            return getContents;
        }
    }
}
