using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.AddQuickLink {
    public record AddQuickLinkCommand(AddQuickLinkDto quickLinkDto) : IRequest<AddQuickLinkDto>;

}
