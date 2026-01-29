using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using CommunityCourtOfJustice.Application.Dtos.PublicationDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.PublicationModel.Command
{
    public record AddPublicationCommand(PublicationDto publicationDto) : IRequest<PublicationDto>;

}
