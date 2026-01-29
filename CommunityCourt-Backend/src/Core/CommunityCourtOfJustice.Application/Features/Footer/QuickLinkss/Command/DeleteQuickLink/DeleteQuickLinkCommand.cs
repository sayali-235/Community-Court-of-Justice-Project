using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.DeleteQuickLink
{
    public record DeleteQuickLinkCommand(int quickLinkId) : IRequest<bool>;

}
