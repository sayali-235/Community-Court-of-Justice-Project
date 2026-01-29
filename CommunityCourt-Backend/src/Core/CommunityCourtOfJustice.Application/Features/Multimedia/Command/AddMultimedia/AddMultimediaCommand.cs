using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Command.AddMultimedia
{
    public record AddMultimediaCommand(AddMultimediaDto addMultimediaDto):IRequest<AddMultimediaDto>;
    
}
