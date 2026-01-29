using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetContentByTypeofPage;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Judges.Query.GetAllJudgeByJudgeType
{
    public class GetAllJudgeByJudgeTypeQueryHandler : IRequestHandler<GetAllJudgeByJudgeTypeQuery, IEnumerable<JudgeDto>>
    {
        readonly IJudgeRepository _judgeRepository;
        readonly IMapper _mapper;
        public GetAllJudgeByJudgeTypeQueryHandler(IJudgeRepository judgeRepository, IMapper mapper)
        {
            _judgeRepository = judgeRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<JudgeDto>> Handle(GetAllJudgeByJudgeTypeQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _judgeRepository.GetAllJudgeByJudgeTypeAsync(request.judgeType,request);
             
            var contents = _mapper.Map<IEnumerable<JudgeDto>>(allContent);
            return contents;
        }
    }
}
