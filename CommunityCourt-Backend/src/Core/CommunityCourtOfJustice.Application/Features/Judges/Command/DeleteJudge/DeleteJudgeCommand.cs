using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Judges.Command.DeleteJudge
{
    public record DeleteJudgeCommand(int judgeId):IRequest<bool>;
   
}
