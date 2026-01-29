using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Command.CreateBrowseCase
{
    public record CreateBrowseCaseCommand (BrowseCaseDto browseCaseDto): IRequest<BrowseCaseDto>;
    
}
