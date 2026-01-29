using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Command.AddAboutUsContent
{
    public record AddAboutUsContentCommand(AddAboutUsContentDto addAboutUsContentDto) : IRequest<AddAboutUsContentDto>;
}
