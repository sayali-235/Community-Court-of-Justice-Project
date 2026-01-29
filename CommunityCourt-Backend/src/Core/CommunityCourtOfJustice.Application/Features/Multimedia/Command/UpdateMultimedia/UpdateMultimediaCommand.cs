using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Command.UpdateMultimedia
{
    public record UpdateMultimediaCommand(int multimediumId, UpdateMultimediaDto updateMultimediumDto):IRequest<UpdateMultimediaDto>;
   
}
