using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.Case;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Features.Case.Command.CreateCase
{
    public  record CreateCaseCommand(CaseDto caseDto) : IRequest<CaseDto>;
}
