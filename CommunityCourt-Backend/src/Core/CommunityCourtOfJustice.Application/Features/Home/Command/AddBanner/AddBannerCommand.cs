using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Command.AddBanner
{
    public record AddBannerCommand(AddBannerDto addBannerDto):IRequest<AddBannerDto>;
     
}
