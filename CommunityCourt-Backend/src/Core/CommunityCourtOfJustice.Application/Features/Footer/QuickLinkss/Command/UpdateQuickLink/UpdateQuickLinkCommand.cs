using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.UpdateQuickLink
{
    public record UpdateQuickLinkCommand(int quickLinkId, UpdateQuickLinkDto updateQuickLinkDto) : IRequest<UpdateQuickLinkDto>;

}
