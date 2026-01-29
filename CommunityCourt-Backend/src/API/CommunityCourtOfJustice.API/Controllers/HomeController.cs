using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using CommunityCourtOfJustice.Application.Features.AboutUs.Command.AddAboutUsContent;
using CommunityCourtOfJustice.Application.Features.AboutUs.Command.UpdateAboutUsContent;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContent;
using CommunityCourtOfJustice.Application.Features.Home.Command.AddBanner;
using CommunityCourtOfJustice.Application.Features.Home.Command.DeleteBanner;
using CommunityCourtOfJustice.Application.Features.Home.Command.UpdateBanner;
using CommunityCourtOfJustice.Application.Features.Home.Query.GetAllBanners;
using CommunityCourtOfJustice.Application.Features.Home.Query.GetAllWelcomeContents;
using CommunityCourtOfJustice.Application.Features.Home.Query.GetBannerById;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public HomeController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("Banner")]
        public async Task<IActionResult> GetBanners([FromQuery]GetAllBannersQuery query)
        {
            var content = await _mediator.Send(query);
            return Ok(content);
        }
        [HttpGet("WelcomeContent")]
        public async Task<IActionResult>GetWelcomeContents()
        {
            var content = await _mediator.Send(new GetAllWelcomeContentsQuery());
            return Ok(content);
        }
        [HttpPost("AddBanner")]
        public async Task<IActionResult> AddBanner(AddBannerDto addBannerDto)
        {
            var result = await _mediator.Send(new AddBannerCommand(addBannerDto));
            return Ok(result);
        }
        [HttpGet("BannerById")]
        public async Task<IActionResult> GetBannerById(int bannerId)
        {
            var result = await _mediator.Send(new GetBannerByIdQuery(bannerId));
            return Ok(result);
        }
        [HttpPut("UpdateBanner")]
        public async Task<IActionResult>UpdateBanner( int bannerId, UpdateBannerDto updateBannerDto)
        {
            var result= await _mediator.Send(new UpdateBannerCommand ( bannerId, updateBannerDto));
            return Ok(result); 
        }
        [HttpDelete("DeleteBanner")]
        public async Task<IActionResult>DeleteBanner(int bannerId)
        {
            var result= await _mediator.Send(new DeleteBannerCommand( bannerId));
            return Ok(result);
        }
    }
}
