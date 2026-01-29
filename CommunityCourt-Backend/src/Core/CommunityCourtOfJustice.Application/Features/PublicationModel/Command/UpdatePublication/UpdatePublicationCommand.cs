using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using CommunityCourtOfJustice.Application.Dtos.PublicationDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.PublicationModel.Command.UpdatePublication
{
    public record UpdatePublicationCommand(int publicationId, PublicationDto publicationDto) : IRequest<PublicationDto>;

}
