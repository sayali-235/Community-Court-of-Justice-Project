using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Home.Command.UpdateBanner
{
    public record UpdateBannerCommand(int bannerId, UpdateBannerDto updateBannerDto):IRequest<UpdateBannerDto>;
     
}
