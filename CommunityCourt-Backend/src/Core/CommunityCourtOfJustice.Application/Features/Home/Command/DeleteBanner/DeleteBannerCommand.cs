using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Command.DeleteBanner
{
    public record DeleteBannerCommand(int bannerId):IRequest<bool>;
     
}
