using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Multimedia.Command.DeleteMultimedia
{
    public record DeleteMultimediaCommand(int multimediaId):IRequest<bool>;
     
}
