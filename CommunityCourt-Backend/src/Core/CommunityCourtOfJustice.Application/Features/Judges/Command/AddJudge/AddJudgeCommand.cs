using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Judges.Command.AddJudge
{
    public record AddJudgeCommand(AddJudgeDto addJudgeDto) :IRequest<AddJudgeDto>;
    
}
