using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Judges.Command.UpdateJudge
{
    public record UpdateJudgeCommand(int judgeId,UpdateJudgeDto updateJudgeDto):IRequest<UpdateJudgeDto>;
   
}
