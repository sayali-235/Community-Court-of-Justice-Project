using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetLegalResourceById
{
    public record GetLegalResourceByIdQuery(int legalResourceId):IRequest<LegalResourceDto>;
   
}
