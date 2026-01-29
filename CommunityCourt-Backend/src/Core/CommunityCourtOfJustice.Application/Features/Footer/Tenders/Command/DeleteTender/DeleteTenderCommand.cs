using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Command.DeleteTender
{
    public record DeleteTenderCommand(int tenderId) : IRequest<bool>;
}
