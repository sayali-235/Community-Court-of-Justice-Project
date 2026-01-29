using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.PublicationModel.Command.DeletePublication
{
    public record DeletePublicationCommand(int publicationId) : IRequest<bool>;

}
